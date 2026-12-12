using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for place review endpoints.</summary>
public sealed class PlaceReviewsApiClient : IPlaceReviewsApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the client with its configured API address.</summary>
    public PlaceReviewsApiClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlaceReviewViewModel>> GetByPlaceAsync(Guid placeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/places/{placeId}/reviews", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PlaceReviewViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<string> CreateAsync(PlaceReviewFormViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/place-reviews", model, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ReviewOperationResult>(cancellationToken: cancellationToken);
        if (!response.IsSuccessStatusCode || result?.Succeeded == false)
        {
            var message = result?.Errors?.FirstOrDefault() ?? result?.Message;
            throw new HttpRequestException(string.IsNullOrWhiteSpace(message) ? "Your review could not be submitted." : message,
                inner: null, statusCode: response.StatusCode);
        }

        return result?.Message ?? "Your review was submitted.";
    }

    private sealed class ReviewOperationResult
    {
        public bool Succeeded { get; init; }
        public string Message { get; init; } = string.Empty;
        public IReadOnlyList<string>? Errors { get; init; }
    }
}
