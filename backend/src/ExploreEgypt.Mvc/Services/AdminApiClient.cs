using System.Net.Http.Json;
using System.Text.Json;
using ExploreEgypt.Mvc.Models.Admin;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for the administrator catalog endpoints.</summary>
public sealed class AdminApiClient : IAdminApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the client with its configured Explore Egypt API address.</summary>
    public AdminApiClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <inheritdoc />
    public async Task<AdminPlacesPageViewModel> GetPlacesAsync(string? search, bool? isPublished, int page, CancellationToken cancellationToken)
    {
        var query = $"api/places/management?page={Math.Max(1, page)}&pageSize=20";
        if (!string.IsNullOrWhiteSpace(search))
        {
            query += $"&search={Uri.EscapeDataString(search.Trim())}";
        }

        if (isPublished.HasValue)
        {
            query += $"&isPublished={isPublished.Value.ToString().ToLowerInvariant()}";
        }

        using var response = await _httpClient.GetAsync(query, cancellationToken);
        response.EnsureSuccessStatusCode();
        var pageData = await response.Content.ReadFromJsonAsync<ManagementPageResponse>(cancellationToken: cancellationToken)
            ?? new ManagementPageResponse();
        return new AdminPlacesPageViewModel
        {
            Search = search,
            IsPublished = isPublished,
            Page = pageData.Page,
            TotalCount = pageData.TotalCount,
            TotalPages = pageData.TotalPages,
            Items = pageData.Items
        };
    }

    /// <inheritdoc />
    public async Task SetPlacePublishedAsync(Guid placeId, bool isPublished, CancellationToken cancellationToken)
    {
        var suffix = isPublished ? "publish" : "hide";
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/places/{placeId}/{suffix}");
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<AdminPlaceFormViewModel?> GetPlaceDetailsAsync(Guid placeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/places/management/{placeId}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        var place = await response.Content.ReadFromJsonAsync<PlaceManagementDetailsApiResponse>(cancellationToken: cancellationToken);
        if (place is null) return null;
        var primary = place.Images.FirstOrDefault(image => image.IsPrimary) ?? place.Images.FirstOrDefault();
        return new AdminPlaceFormViewModel
        {
            PlaceId = place.PlaceId,
            GovernorateId = place.GovernorateId,
            CategoryId = place.CategoryId,
            Name = place.Name,
            Description = place.Description,
            Address = place.Address,
            Latitude = place.Latitude,
            Longitude = place.Longitude,
            IsHiddenGem = place.IsHiddenGem,
            IsPublished = place.IsPublished,
            ImageUrl = primary?.ImageUrl,
            ImageAltText = primary?.AltText ?? string.Empty,
            PrimaryImageId = primary?.PlaceImageId,
            Images = place.Images.OrderBy(image => image.DisplayOrder)
                .Select(image => new AdminPlaceImageViewModel
                {
                    PlaceImageId = image.PlaceImageId,
                    ImageUrl = image.ImageUrl,
                    AltText = image.AltText,
                    IsPrimary = image.IsPrimary,
                    DisplayOrder = image.DisplayOrder
                }).ToList()
        };
    }

    public async Task<Guid> CreatePlaceAsync(AdminPlaceFormViewModel request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/places", new
        {
            request.GovernorateId, request.CategoryId, request.Name, request.Description,
            request.Address, request.Latitude, request.Longitude, request.IsHiddenGem
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var data = document.RootElement.TryGetProperty("data", out var envelopeData) ? envelopeData : document.RootElement;
        var placeId = data.GetProperty("placeId").GetGuid();
        await SavePrimaryImageAsync(placeId, request, cancellationToken);
        return placeId;
    }

    public async Task UpdatePlaceAsync(AdminPlaceFormViewModel request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/places/{request.PlaceId}", new
        {
            request.GovernorateId, request.CategoryId, request.Name, request.Description,
            request.Address, request.Latitude, request.Longitude, request.IsHiddenGem
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
        await SavePrimaryImageAsync(request.PlaceId, request, cancellationToken);
    }

    public async Task DeletePlaceAsync(Guid placeId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"api/places/{placeId}", cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException(ReadApiError(body), null, response.StatusCode);
        }
    }

    public async Task AddPlaceImageAsync(Guid placeId, string imageUrl, string altText, CancellationToken cancellationToken)
    {
        var displayOrder = (await GetPlaceDetailsAsync(placeId, cancellationToken))?.Images
            .Select(image => image.DisplayOrder).DefaultIfEmpty(-1).Max() + 1 ?? 0;
        using var response = await _httpClient.PostAsJsonAsync($"api/places/{placeId}/images", new
        {
            ImageUrl = imageUrl.Trim(), AltText = altText.Trim(), IsPrimary = false, DisplayOrder = displayOrder
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SetPrimaryPlaceImageAsync(Guid placeId, AdminPlaceImageViewModel image, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/places/{placeId}/images/{image.PlaceImageId}", new
        {
            image.ImageUrl, image.AltText, IsPrimary = true, image.DisplayOrder
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeletePlaceImageAsync(Guid placeId, Guid imageId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.DeleteAsync($"api/places/{placeId}/images/{imageId}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task SavePrimaryImageAsync(Guid placeId, AdminPlaceFormViewModel request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl)) return;
        if (request.PrimaryImageId is Guid imageId)
        {
            using var response = await _httpClient.PutAsJsonAsync($"api/places/{placeId}/images/{imageId}", new
            {
                ImageUrl = request.ImageUrl.Trim(), AltText = request.ImageAltText, IsPrimary = true, DisplayOrder = 0
            }, cancellationToken);
            response.EnsureSuccessStatusCode();
            return;
        }

        using var createResponse = await _httpClient.PostAsJsonAsync($"api/places/{placeId}/images", new
        {
            ImageUrl = request.ImageUrl.Trim(), AltText = request.ImageAltText, IsPrimary = true, DisplayOrder = 0
        }, cancellationToken);
        createResponse.EnsureSuccessStatusCode();
    }

    private static string ReadApiError(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            foreach (var property in new[] { "message", "detail", "title" })
                if (document.RootElement.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String)
                    return value.GetString() ?? "The place could not be deleted.";
        }
        catch (JsonException) { }
        return string.IsNullOrWhiteSpace(body) ? "The place could not be deleted." : body;
    }

    private sealed class PlaceManagementDetailsApiResponse
    {
        public Guid PlaceId { get; init; }
        public int GovernorateId { get; init; }
        public int CategoryId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public string Address { get; init; } = string.Empty;
        public decimal Latitude { get; init; }
        public decimal Longitude { get; init; }
        public bool IsHiddenGem { get; init; }
        public bool IsPublished { get; init; }
        public List<PlaceManagementImageApiResponse> Images { get; init; } = [];
    }

    private sealed class PlaceManagementImageApiResponse
    {
        public Guid PlaceImageId { get; init; }
        public string ImageUrl { get; init; } = string.Empty;
        public string AltText { get; init; } = string.Empty;
        public bool IsPrimary { get; init; }
        public int DisplayOrder { get; init; }
    }

    /// <inheritdoc />
    public async Task<ExploreEgypt.Mvc.Models.Companies.CompanyDetailsViewModel?> GetCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/{companyId}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ExploreEgypt.Mvc.Models.Companies.CompanyDetailsViewModel>(cancellationToken: cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<AdminCompanyDocumentViewModel>> GetCompanyDocumentsAsync(Guid companyId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/{companyId}/documents", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<AdminCompanyDocumentViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<(byte[] Content, string ContentType, string FileName)> DownloadCompanyDocumentAsync(Guid companyId, Guid documentId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/companies/{companyId}/documents/{documentId}/download", cancellationToken);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? "company-document";
        return (bytes, response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream", fileName);
    }

    /// <inheritdoc />
    public async Task ReviewCompanyAsync(Guid companyId, bool isApproved, CancellationToken cancellationToken)
    {
        var status = isApproved ? 1 : 2;
        using var response = await _httpClient.PatchAsJsonAsync($"api/companies/{companyId}/review", new { Status = status }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    /// <inheritdoc />
    public async Task<AdminManagementPageViewModel<AdminCompanyViewModel>> GetCompaniesAsync(string? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = $"api/companies/management?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 100)}";
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "all", StringComparison.OrdinalIgnoreCase))
        {
            query += $"&status={Uri.EscapeDataString(status)}";
        }

        using var response = await _httpClient.GetAsync(query, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AdminManagementPageViewModel<AdminCompanyViewModel>>(cancellationToken: cancellationToken)
            ?? new AdminManagementPageViewModel<AdminCompanyViewModel>();
    }

    /// <inheritdoc />
    public async Task<AdminManagementPageViewModel<AdminTourViewModel>> GetToursAsync(bool? isPublished, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = $"api/companies/management/tours?page={Math.Max(1, page)}&pageSize={Math.Clamp(pageSize, 1, 100)}";
        if (isPublished.HasValue)
        {
            query += $"&isPublished={isPublished.Value.ToString().ToLowerInvariant()}";
        }

        using var response = await _httpClient.GetAsync(query, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AdminManagementPageViewModel<AdminTourViewModel>>(cancellationToken: cancellationToken)
            ?? new AdminManagementPageViewModel<AdminTourViewModel>();
    }

    /// <inheritdoc />
    public async Task<int> GetTravelerCountAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/users/management/traveler-count", cancellationToken);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CountResponse>(cancellationToken: cancellationToken);
        return result?.Count ?? 0;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ManagedPlaceViewModel>> GetRecentlyPublishedPlacesAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("api/places/management/recently-published?take=5", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ManagedPlaceViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<AdminOverviewViewModel> GetOverviewAsync(CancellationToken cancellationToken)
    {
        var companiesTask = GetCompaniesAsync(null, 1, 5, cancellationToken);
        var pendingCompaniesTask = GetCompaniesAsync("Pending", 1, 1, cancellationToken);
        var toursTask = GetToursAsync(null, 1, 5, cancellationToken);
        var publishedToursTask = GetToursAsync(true, 1, 1, cancellationToken);
        var unpublishedToursTask = GetToursAsync(false, 1, 1, cancellationToken);
        var publishedPlacesTask = GetPlacesAsync(null, true, 1, cancellationToken);
        var unpublishedPlacesTask = GetPlacesAsync(null, false, 1, cancellationToken);
        var travelerCountTask = GetTravelerCountAsync(cancellationToken);
        var recentlyPublishedPlacesTask = GetRecentlyPublishedPlacesAsync(cancellationToken);

        await Task.WhenAll(companiesTask, pendingCompaniesTask, toursTask, publishedToursTask,
            unpublishedToursTask, publishedPlacesTask, unpublishedPlacesTask, travelerCountTask, recentlyPublishedPlacesTask);

        var companies = await companiesTask;
        var pendingCompanies = await pendingCompaniesTask;
        var tours = await toursTask;
        var publishedTours = await publishedToursTask;
        var unpublishedTours = await unpublishedToursTask;
        var publishedPlaces = await publishedPlacesTask;
        var unpublishedPlaces = await unpublishedPlacesTask;

        return new AdminOverviewViewModel
        {
            CompanyCount = companies.TotalCount,
            PendingCompanyCount = pendingCompanies.TotalCount,
            TourCount = tours.TotalCount,
            PublishedTourCount = publishedTours.TotalCount,
            UnpublishedTourCount = unpublishedTours.TotalCount,
            PublishedPlaceCount = publishedPlaces.TotalCount,
            UnpublishedPlaceCount = unpublishedPlaces.TotalCount,
            TravelerCount = await travelerCountTask,
            RecentCompanies = companies.Items,
            RecentTours = tours.Items,
            RecentlyPublishedPlaces = await recentlyPublishedPlacesTask
        };
    }

    private sealed class ManagementPageResponse
    {
        public List<ManagedPlaceViewModel> Items { get; init; } = [];
        public int Page { get; init; } = 1;
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
    }

    private sealed class CountResponse
    {
        public int Count { get; init; }
    }
}
