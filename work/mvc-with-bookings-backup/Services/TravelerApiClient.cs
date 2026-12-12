using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Tours;
using ExploreEgypt.Mvc.Models.Traveler;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for signed-in traveler features.</summary>
public sealed class TravelerApiClient : ITravelerApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the traveler client.</summary>
    public TravelerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FavoritePlaceViewModel>> GetFavoritesAsync(
        CancellationToken cancellationToken)
    {
        return await _httpClient.GetFromJsonAsync<List<FavoritePlaceViewModel>>(
                   "api/favorites",
                   cancellationToken)
               ?? [];
    }

    /// <inheritdoc />
    public async Task<string> AddFavoriteAsync(Guid placeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/favorites",
            new { PlaceId = placeId },
            cancellationToken);
        return await ReadOperationMessageAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<string> RemoveFavoriteAsync(Guid placeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"api/favorites/{placeId}", cancellationToken);
        return await ReadOperationMessageAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<TravelerBookingViewModel>> GetMyBookingsAsync(
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/bookings/my", cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ApiResult<List<TravelerBookingViewModel>>>(
            cancellationToken: cancellationToken);
        return result?.Data ?? [];
    }

    /// <inheritdoc />
    public async Task<TourDepartureViewModel?> GetDepartureAsync(
        Guid departureId,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            $"api/companies/departures/{departureId}",
            cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        var departure = await response.Content.ReadFromJsonAsync<DepartureApiResponse>(
            cancellationToken: cancellationToken);
        if (departure is null)
        {
            return null;
        }

        return new TourDepartureViewModel
        {
            TourId = departure.TourId,
            TourTitle = departure.TourTitle,
            DepartureId = departure.DepartureId,
            StartAt = departure.StartAt,
            EndAt = departure.EndAt,
            AvailableSeats = departure.AvailableSeats
        };
    }

    /// <inheritdoc />
    public async Task<string> CreateBookingAsync(
        Guid departureId,
        int participantCount,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/bookings",
            new { DepartureId = departureId, ParticipantCount = participantCount },
            cancellationToken);
        return await ReadOperationMessageAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<string> CancelBookingAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/bookings/{bookingId}/cancel");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        return await ReadOperationMessageAsync(response, cancellationToken);
    }

    private static async Task<string> ReadOperationMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var result = await response.Content.ReadFromJsonAsync<ApiResult<object>>(
            cancellationToken: cancellationToken);
        if (!response.IsSuccessStatusCode || result?.Succeeded == false)
        {
            var message = result?.Errors?.FirstOrDefault() ?? result?.Message;
            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(message)
                    ? "The requested operation could not be completed."
                    : message,
                inner: null,
                statusCode: response.StatusCode);
        }

        return result?.Message ?? "Your request was completed.";
    }

    private sealed class ApiResult<T>
    {
        public bool Succeeded { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
        public IReadOnlyList<string>? Errors { get; init; }
    }

    private sealed class DepartureApiResponse
    {
        public Guid DepartureId { get; init; }
        public Guid TourId { get; init; }
        public string TourTitle { get; init; } = string.Empty;
        public DateTime StartAt { get; init; }
        public DateTime EndAt { get; init; }
        public int AvailableSeats { get; init; }
    }
}
