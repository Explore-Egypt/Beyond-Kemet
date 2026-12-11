using System.Net.Http.Json;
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

}
