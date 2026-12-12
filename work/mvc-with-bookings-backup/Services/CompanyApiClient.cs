using System.Net;
using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Companies;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for company registration, tours, and departure management.</summary>
public sealed class CompanyApiClient : ICompanyApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the client with its configured Explore Egypt API address.</summary>
    public CompanyApiClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <inheritdoc />
    public async Task<CompanyDetailsViewModel?> GetMyCompanyAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/companies/me", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<CompanyDetailsViewModel>(cancellationToken: cancellationToken);
    }

    /// <inheritdoc />
    public async Task RegisterCompanyAsync(CompanyApplicationViewModel model, CancellationToken cancellationToken)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(model.Name), "Name");
        content.Add(new StringContent(model.LicenseNumber), "LicenseNumber");
        AddFile(content, model.TourismLicense!, "TourismLicense");
        AddFile(content, model.CommercialRegistration!, "CommercialRegistration");

        using var response = await _httpClient.PostAsync("api/companies/register", content, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CompanyTourViewModel>> GetMyToursAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/companies/me/tours", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CompanyTourViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task CreateTourAsync(CompanyTourFormViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/companies/me/tours", model, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateTourAsync(Guid tourId, CompanyTourFormViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/companies/me/tours/{tourId}", model, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CompanyTourStopViewModel>> GetTourStopsAsync(Guid tourId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/tours/{tourId}/stops", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CompanyTourStopViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task AddTourStopAsync(Guid tourId, AddCompanyTourStopViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync($"api/companies/me/tours/{tourId}/stops", model, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task ReorderTourStopsAsync(Guid tourId, IReadOnlyList<Guid> stopIds, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync(
            $"api/companies/me/tours/{tourId}/stops/reorder",
            new { TourStopIds = stopIds },
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveTourStopAsync(Guid tourId, Guid stopId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"api/companies/me/tours/{tourId}/stops/{stopId}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SetTourPublishedAsync(Guid tourId, bool isPublished, CancellationToken cancellationToken)
    {
        var action = isPublished ? "publish" : "unpublish";
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/companies/me/tours/{tourId}/{action}");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CompanyDepartureViewModel>> GetDeparturesAsync(Guid tourId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/tours/{tourId}/departures", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CompanyDepartureViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task CreateDepartureAsync(Guid tourId, CompanyDepartureFormViewModel model, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync($"api/companies/me/tours/{tourId}/departures", model, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CompanyBookingViewModel>> GetCompanyBookingsAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/company/bookings", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ApiResult<List<CompanyBookingViewModel>>>(cancellationToken: cancellationToken);
        return result?.Data ?? [];
    }

    /// <inheritdoc />
    public async Task DecideBookingAsync(Guid bookingId, bool isAccepted, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PatchAsJsonAsync(
            $"api/company/bookings/{bookingId}/decision",
            new { IsAccepted = isAccepted },
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static void AddFile(MultipartFormDataContent content, Microsoft.AspNetCore.Http.IFormFile file, string fieldName)
    {
        var fileContent = new StreamContent(file.OpenReadStream());
        if (!string.IsNullOrWhiteSpace(file.ContentType))
        {
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        }

        content.Add(fileContent, fieldName, Path.GetFileName(file.FileName));
    }

    private sealed class ApiResult<T>
    {
        public bool Succeeded { get; init; }
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = body;
        try
        {
            var error = System.Text.Json.JsonDocument.Parse(body);
            message = error.RootElement.TryGetProperty("message", out var messageValue)
                ? messageValue.GetString() ?? body
                : error.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == System.Text.Json.JsonValueKind.Array
                    ? string.Join(" ", errors.EnumerateArray().Select(item => item.GetString()))
                    : body;
        }
        catch (System.Text.Json.JsonException)
        {
            // Keep the response text when the API does not return JSON.
        }

        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(message) ? "The company request could not be completed." : message,
            inner: null,
            statusCode: response.StatusCode);
    }
}
