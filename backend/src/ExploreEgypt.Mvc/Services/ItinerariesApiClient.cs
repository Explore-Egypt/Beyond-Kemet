using System.Net.Http.Json;
using System.Text.Json;
using ExploreEgypt.Mvc.Models.Itineraries;

namespace ExploreEgypt.Mvc.Services;

public sealed class ItinerariesApiClient(HttpClient httpClient) : IItinerariesApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public Task<IReadOnlyList<ItinerarySummaryViewModel>> GetMineAsync(CancellationToken cancellationToken) =>
        SendAsync<IReadOnlyList<ItinerarySummaryViewModel>>(
            () => httpClient.GetAsync("api/itineraries/me", cancellationToken), cancellationToken);

    public async Task<ItineraryDetailsViewModel> GenerateAsync(GenerateItineraryFormViewModel request, CancellationToken cancellationToken)
    {
        var generated = await SendAsync<GeneratedItineraryResponseViewModel>(
            () => httpClient.PostAsJsonAsync("api/itineraries/generate", new
            {
                request.Title,
                request.DurationDays,
                request.MaxPlacesPerDay,
                request.GovernorateId,
                request.CategoryId,
                request.Budget,
                request.IncludeHiddenGems,
                request.AreaPreference
            }, cancellationToken), cancellationToken);
        generated.Itinerary.Provider = generated.Provider;
        generated.Itinerary.PlanNotes = generated.PlanNotes;
        return generated.Itinerary;
    }

    public Task<ItineraryDetailsViewModel> GetByIdAsync(Guid itineraryId, CancellationToken cancellationToken) =>
        SendAsync<ItineraryDetailsViewModel>(
            () => httpClient.GetAsync($"api/itineraries/{itineraryId}", cancellationToken), cancellationToken);

    public Task<ItineraryDetailsViewModel> UpdateAsync(UpdateItineraryFormViewModel request, CancellationToken cancellationToken) =>
        SendAsync<ItineraryDetailsViewModel>(
            () => httpClient.PutAsJsonAsync($"api/itineraries/{request.ItineraryId}", new
            {
                request.Title,
                request.DurationDays,
                request.AreaPreference,
                request.Budget,
                Items = request.Items.Select(item => new
                {
                    item.PlaceId,
                    item.DayNumber,
                    item.ItemOrder,
                    item.Notes
                })
            }, cancellationToken), cancellationToken);

    public async Task DeleteAsync(Guid itineraryId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.DeleteAsync($"api/itineraries/{itineraryId}", cancellationToken);
        await ReadAsync<JsonElement?>(response, cancellationToken);
    }

    private async Task<T> SendAsync<T>(Func<Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
    {
        using var response = await send();
        return await ReadAsync<T>(response, cancellationToken)
            ?? throw new HttpRequestException("The API did not return itinerary data.");
    }

    private static async Task<T?> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonDocument? document = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(body)) document = JsonDocument.Parse(body);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(ReadError(document, body), null, response.StatusCode);
            }

            if (document is null) return default;
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("succeeded", out var succeeded))
            {
                if (succeeded.ValueKind == JsonValueKind.False)
                    throw new HttpRequestException(ReadError(document, body), null, response.StatusCode);
                if (root.TryGetProperty("data", out var data)) return data.Deserialize<T>(JsonOptions);
            }

            return root.Deserialize<T>(JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new HttpRequestException("The API returned an unreadable itinerary response.", exception, response.StatusCode);
        }
        finally
        {
            document?.Dispose();
        }
    }

    private static string ReadError(JsonDocument? document, string body)
    {
        if (document is null) return string.IsNullOrWhiteSpace(body) ? "The itinerary request could not be completed." : body;
        var root = document.RootElement;
        foreach (var property in new[] { "message", "detail", "title" })
        {
            if (root.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()))
                return value.GetString()!;
        }

        if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array)
            return string.Join(" ", errors.EnumerateArray().Where(item => item.ValueKind == JsonValueKind.String).Select(item => item.GetString()));
        if (root.TryGetProperty("message", out var nestedMessage) && nestedMessage.ValueKind == JsonValueKind.String)
            return nestedMessage.GetString() ?? "The itinerary request could not be completed.";
        return "The itinerary request could not be completed.";
    }
}
