using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Tours;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for company review endpoints.</summary>
public sealed class CompanyReviewsApiClient : ICompanyReviewsApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the client with its configured API address.</summary>
    public CompanyReviewsApiClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <inheritdoc />
    public async Task<IReadOnlyList<CompanyReviewViewModel>> GetByCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/{companyId}/reviews", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<CompanyReviewViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<string> CreateAsync(CompanyReviewFormViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/company-reviews", model, cancellationToken);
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
