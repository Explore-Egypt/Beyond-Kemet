using System.Net.Http.Json;
using System.Text.Json;
using ExploreEgypt.Mvc.Models.Bookings;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for the authenticated booking workflow.</summary>
public sealed class BookingsApiClient(HttpClient httpClient) : IBookingsApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public Task<IReadOnlyList<BookingViewModel>> GetMyBookingsAsync(CancellationToken cancellationToken) =>
        GetListAsync<BookingViewModel>("api/bookings/my", cancellationToken);

    public Task<IReadOnlyList<BookingViewModel>> GetCompanyBookingsAsync(CancellationToken cancellationToken) =>
        GetListAsync<BookingViewModel>("api/company/bookings", cancellationToken);

    public async Task<BookingViewModel> CreateBookingAsync(CreateBookingViewModel request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("api/bookings", new
        {
            request.DepartureId,
            request.ParticipantCount
        }, cancellationToken);
        return await ReadDataAsync<BookingViewModel>(response, cancellationToken)
               ?? throw new HttpRequestException("The API did not return the created booking.");
    }

    public async Task<BookingViewModel> DecideBookingAsync(Guid bookingId, bool isAccepted, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/company/bookings/{bookingId}/decision")
        {
            Content = JsonContent.Create(new { IsAccepted = isAccepted })
        };
        using var response = await httpClient.SendAsync(request, cancellationToken);
        return await ReadDataAsync<BookingViewModel>(response, cancellationToken)
               ?? throw new HttpRequestException("The API did not return the updated booking.");
    }

    public async Task CancelBookingAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/bookings/{bookingId}/cancel");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        _ = await ReadDataAsync<JsonElement?>(response, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> GetListAsync<T>(string uri, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(uri, cancellationToken);
        var items = await ReadDataAsync<List<T>>(response, cancellationToken);
        return items ?? [];
    }

    private static async Task<T?> ReadDataAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        JsonDocument? document = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(body))
            {
                document = JsonDocument.Parse(body);
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(ReadError(document, body), inner: null, statusCode: response.StatusCode);
            }

            if (document is null)
            {
                return default;
            }

            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("succeeded", out var succeeded))
            {
                if (succeeded.ValueKind == JsonValueKind.False)
                {
                    throw new HttpRequestException(ReadError(document, body), inner: null, statusCode: response.StatusCode);
                }

                if (root.TryGetProperty("data", out var data))
                {
                    return data.Deserialize<T>(JsonOptions);
                }

                return default;
            }

            return root.Deserialize<T>(JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new HttpRequestException("The API returned an unreadable booking response.", exception, response.StatusCode);
        }
        finally
        {
            document?.Dispose();
        }
    }

    private static string ReadError(JsonDocument? document, string body)
    {
        if (document is null)
        {
            return string.IsNullOrWhiteSpace(body) ? "The booking request could not be completed." : body;
        }

        var root = document.RootElement;
        foreach (var name in new[] { "message", "detail", "title" })
        {
            if (root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(value.GetString()))
            {
                return value.GetString()!;
            }
        }

        if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array)
        {
            var messages = errors.EnumerateArray().Select(item => item.ValueKind == JsonValueKind.String ? item.GetString() : null)
                .Where(message => !string.IsNullOrWhiteSpace(message));
            var combined = string.Join(" ", messages);
            if (!string.IsNullOrWhiteSpace(combined)) return combined;
        }

        return "The booking request could not be completed.";
    }
}
