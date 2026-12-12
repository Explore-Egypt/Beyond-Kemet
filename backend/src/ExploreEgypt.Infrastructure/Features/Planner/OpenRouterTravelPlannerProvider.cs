using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Planner.DTOs;
using ExploreEgypt.Application.Features.Planner.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ExploreEgypt.Infrastructure.Features.Planner;

/// <summary>
/// The optional AI planner. It asks an OpenRouter chat model for a day-by-day
/// plan built only from the candidate places the service already loaded, and
/// returns the same plan shape as the rule-based planner.
///
/// It is registered only when Planner:Ai:ApiKey is set. Without that key the
/// rule-based planner stays in place, so the project runs with no key, no
/// network call and no cost. Optional settings: Planner:Ai:Model (model name)
/// and Planner:Ai:BaseUrl (API base address).
/// </summary>
public sealed class OpenRouterTravelPlannerProvider : IAiTravelPlannerProvider
{
    private const string DefaultBaseUrl = "https://openrouter.ai/api/v1";
    private const string DefaultModel = "openai/gpt-4o-mini";
    private const int MaxDescriptionLength = 400;
    private const int MaxNoteLength = 1000;
    private const int MaxErrorBodyLength = 300;

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _endpoint;

    /// <summary>
    /// Initializes a new instance of the OpenRouterTravelPlannerProvider class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to reach OpenRouter.</param>
    /// <param name="configuration">The configuration holding the Planner:Ai settings.</param>
    public OpenRouterTravelPlannerProvider(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Planner:Ai:ApiKey"] ?? string.Empty;

        var model = configuration["Planner:Ai:Model"];
        _model = string.IsNullOrWhiteSpace(model)
            ? DefaultModel
            : model.Trim();

        var baseUrl = configuration["Planner:Ai:BaseUrl"];
        var root = string.IsNullOrWhiteSpace(baseUrl)
            ? DefaultBaseUrl
            : baseUrl.Trim().TrimEnd('/');

        _endpoint = root + "/chat/completions";
    }

    /// <summary>Gets the name of the provider, shown with every generated plan.</summary>
    public string ProviderName => "OpenRouter";

    /// <summary>
    /// Builds a plan from the candidates and constraints it is given.
    /// </summary>
    /// <param name="request">The candidates and the traveler's constraints.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The plan, or a failure describing why no plan was built.</returns>
    public async Task<Result<AiItineraryPlan>> BuildPlanAsync(
        AiItineraryPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return Result<AiItineraryPlan>.Failure(
                "Planner:Ai:ApiKey is not configured, so the AI planner cannot run.");
        }

        var candidates = request.Candidates ?? new List<AiPlaceCandidate>();

        if (candidates.Count == 0)
        {
            return Result<AiItineraryPlan>.Failure(
                "No candidate places were supplied.");
        }

        var days = Math.Max(1, request.DurationDays);
        var maxPerDay = Math.Max(1, request.MaxPlacesPerDay);

        string? content;

        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, _endpoint);
            message.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
            message.Headers.TryAddWithoutValidation("X-Title", "ExploreEgypt");
            message.Content = new StringContent(
                BuildRequestBody(request, candidates, days, maxPerDay),
                Encoding.UTF8,
                "application/json");

            using var response = await _httpClient.SendAsync(
                message, cancellationToken);

            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return Result<AiItineraryPlan>.Failure(
                    $"The AI planner returned {(int)response.StatusCode} " +
                    $"({response.ReasonPhrase}). {Shorten(body, MaxErrorBodyLength)}");
            }

            content = ReadMessageContent(body);

            if (string.IsNullOrWhiteSpace(content))
            {
                return Result<AiItineraryPlan>.Failure(
                    "The AI planner returned an empty answer.");
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<AiItineraryPlan>.Failure(
                "The AI planner did not answer in time.");
        }
        catch (HttpRequestException exception)
        {
            return Result<AiItineraryPlan>.Failure(
                $"The AI planner could not be reached: {exception.Message}");
        }

        AiItineraryPlan? plan;

        try
        {
            plan = ParsePlan(content, days, maxPerDay, candidates);
        }
        catch (JsonException)
        {
            return Result<AiItineraryPlan>.Failure(
                "The AI planner returned an answer that is not valid JSON.");
        }

        if (plan is null || plan.Items.Count == 0)
        {
            return Result<AiItineraryPlan>.Failure(
                "The AI planner did not return any usable stop.");
        }

        return Result<AiItineraryPlan>.Success(plan, "Plan built by the AI planner.");
    }

    private string BuildRequestBody(
        AiItineraryPlanRequest request,
        List<AiPlaceCandidate> candidates,
        int days,
        int maxPerDay)
    {
        var constraints = new
        {
            durationDays = days,
            maxPlacesPerDay = maxPerDay,
            areaPreference = request.AreaPreference,
            budgetEgp = request.Budget,
            requestedTitle = request.Title
        };

        var places = candidates.Select(candidate => new
        {
            placeId = candidate.PlaceId,
            name = candidate.Name,
            governorate = candidate.GovernorateName,
            category = candidate.CategoryName,
            hiddenGem = candidate.IsHiddenGem,
            entryCostEgp = candidate.EntryCost,
            latitude = candidate.Latitude,
            longitude = candidate.Longitude,
            description = Shorten(candidate.Description, MaxDescriptionLength)
        }).ToList();

        var instructions =
            "You are a travel planner for Egypt. Build a day-by-day itinerary " +
            "using only the places in the candidate list. Answer with JSON only, " +
            "without markdown, in this shape: {\"title\": string, " +
            "\"notes\": [string], \"items\": [{\"placeId\": string, " +
            "\"dayNumber\": number, \"itemOrder\": number, \"notes\": string}]}. " +
            $"Use dayNumber from 1 to {days}, put at most {maxPerDay} places in a " +
            "day, group geographically close places on the same day using their " +
            "latitude and longitude, order each day to minimize travel distance, " +
            "never repeat a placeId, and copy every placeId exactly as it " +
            "appears in the candidates. Keep the total entry cost inside the " +
            "budget when one is given. Write one short sentence per stop.";

        var payload = new
        {
            model = _model,
            temperature = 0.2,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = instructions },
                new
                {
                    role = "user",
                    content = JsonSerializer.Serialize(new { constraints, candidates = places })
                }
            }
        };

        return JsonSerializer.Serialize(payload);
    }

    private AiItineraryPlan? ParsePlan(
        string content,
        int days,
        int maxPerDay,
        List<AiPlaceCandidate> candidates)
    {
        using var document = JsonDocument.Parse(StripCodeFence(content));

        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var allowedPlaceIds = candidates
            .Select(candidate => candidate.PlaceId)
            .ToHashSet();

        var usedPlaceIds = new HashSet<Guid>();
        var usedPerDay = new Dictionary<int, int>();
        var items = new List<AiItineraryPlanItem>();

        if (root.TryGetProperty("items", out var itemsElement) &&
            itemsElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in itemsElement.EnumerateArray())
            {
                if (items.Count >= days * maxPerDay)
                {
                    break;
                }

                if (element.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                if (!TryReadPlaceId(element, out var placeId) ||
                    !allowedPlaceIds.Contains(placeId) ||
                    !usedPlaceIds.Add(placeId))
                {
                    continue;
                }

                var dayNumber = Math.Clamp(ReadInt(element, "dayNumber", 1), 1, days);

                usedPerDay.TryGetValue(dayNumber, out var usedInDay);

                if (usedInDay >= maxPerDay)
                {
                    continue;
                }

                var itemOrder = usedInDay + 1;

                items.Add(new AiItineraryPlanItem
                {
                    PlaceId = placeId,
                    DayNumber = dayNumber,
                    ItemOrder = itemOrder,
                    Notes = Shorten(ReadString(element, "notes"), MaxNoteLength)
                });

                usedPerDay[dayNumber] = itemOrder;
            }
        }

        if (items.Count == 0)
        {
            return null;
        }

        var notes = new List<string>();

        if (root.TryGetProperty("notes", out var notesElement) &&
            notesElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var note in notesElement.EnumerateArray())
            {
                if (note.ValueKind == JsonValueKind.String &&
                    Shorten(note.GetString(), MaxNoteLength) is { Length: > 0 } text)
                {
                    notes.Add(text);
                }
            }
        }

        notes.Add($"Plan written by the OpenRouter model {_model}.");

        return new AiItineraryPlan
        {
            Title = Shorten(ReadString(root, "title"), 200),
            Items = items,
            Notes = notes
        };
    }

    private static string? ReadMessageContent(string body)
    {
        using var document = JsonDocument.Parse(body);

        if (!document.RootElement.TryGetProperty("choices", out var choices) ||
            choices.ValueKind != JsonValueKind.Array ||
            choices.GetArrayLength() == 0)
        {
            return null;
        }

        var first = choices[0];

        if (!first.TryGetProperty("message", out var message) ||
            !message.TryGetProperty("content", out var content) ||
            content.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return content.GetString();
    }

    private static bool TryReadPlaceId(JsonElement element, out Guid placeId)
    {
        placeId = Guid.Empty;

        if (!element.TryGetProperty("placeId", out var value))
        {
            return false;
        }

        return value.ValueKind == JsonValueKind.String &&
            Guid.TryParse(value.GetString(), out placeId);
    }

    private static int ReadInt(JsonElement element, string name, int fallback)
    {
        if (!element.TryGetProperty(name, out var value))
        {
            return fallback;
        }

        if (value.ValueKind == JsonValueKind.Number &&
            value.TryGetInt32(out var number))
        {
            return number;
        }

        return value.ValueKind == JsonValueKind.String &&
            int.TryParse(value.GetString(), out number)
            ? number
            : fallback;
    }

    private static string ReadString(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value))
        {
            return string.Empty;
        }

        return value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    private static string StripCodeFence(string content)
    {
        var trimmed = content.Trim();

        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }

        var firstLineEnd = trimmed.IndexOf('\n');

        if (firstLineEnd < 0)
        {
            return trimmed;
        }

        trimmed = trimmed[(firstLineEnd + 1)..].Trim();

        return trimmed.EndsWith("```", StringComparison.Ordinal)
            ? trimmed[..^3].Trim()
            : trimmed;
    }

    private static string Shorten(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmed = value.Trim();

        return trimmed.Length > maxLength
            ? trimmed[..maxLength]
            : trimmed;
    }
}
