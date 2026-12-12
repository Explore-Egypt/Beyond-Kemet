using System.Net.Http.Json;
using ExploreEgypt.Mvc.Models.Places;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for the public Places API endpoints.</summary>
public sealed class PlacesApiClient : IPlacesApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Creates the client with its configured API address.</summary>
    /// <param name="httpClient">Typed HTTP client configured for the Explore Egypt API.</param>
    public PlacesApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<PlaceSearchPageViewModel> GetPublishedPlacesAsync(
        string? search,
        int? governorateId,
        int? categoryId,
        bool? isHiddenGem,
        int page,
        CancellationToken cancellationToken)
    {
        var query = $"api/places?page={Math.Max(1, page)}&pageSize=12";
        if (!string.IsNullOrWhiteSpace(search))
        {
            query += $"&search={Uri.EscapeDataString(search.Trim())}";
        }

        if (governorateId.HasValue)
        {
            query += $"&governorateId={governorateId.Value}";
        }

        if (categoryId.HasValue)
        {
            query += $"&categoryId={categoryId.Value}";
        }

        if (isHiddenGem.HasValue)
        {
            query += $"&isHiddenGem={isHiddenGem.Value.ToString().ToLowerInvariant()}";
        }

        using var response = await _httpClient.GetAsync(
            query,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var pageResult = await response.Content.ReadFromJsonAsync<PlaceSearchPageViewModel>(
            cancellationToken: cancellationToken);

        return pageResult is null
            ? new PlaceSearchPageViewModel { Search = search?.Trim() ?? string.Empty }
            : new PlaceSearchPageViewModel
            {
                Items = pageResult.Items,
                Page = pageResult.Page,
                PageSize = pageResult.PageSize,
                TotalCount = pageResult.TotalCount,
                TotalPages = pageResult.TotalPages,
                Search = search?.Trim() ?? string.Empty,
                GovernorateId = governorateId,
                CategoryId = categoryId,
                IsHiddenGem = isHiddenGem
            };
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyList<CatalogFilterOptionViewModel> Governorates,
        IReadOnlyList<CatalogFilterOptionViewModel> Categories)> GetCatalogFiltersAsync(
        CancellationToken cancellationToken)
    {
        var governoratesTask = _httpClient.GetFromJsonAsync<List<GovernorateApiResponse>>(
            "api/governorates",
            cancellationToken);
        var categoriesTask = _httpClient.GetFromJsonAsync<List<CategoryApiResponse>>(
            "api/categories",
            cancellationToken);

        await Task.WhenAll(governoratesTask, categoriesTask);

        var governorates = (await governoratesTask ?? [])
            .Select(item => new CatalogFilterOptionViewModel
            {
                Id = item.GovernorateId,
                Name = item.Name
            })
            .ToArray();

        var categories = (await categoriesTask ?? [])
            .Select(item => new CatalogFilterOptionViewModel
            {
                Id = item.CategoryId,
                Name = item.ParentCategoryName is null
                    ? item.Name
                    : $"{item.ParentCategoryName} / {item.Name}"
            })
            .ToArray();

        return (governorates, categories);
    }

    /// <inheritdoc />
    public async Task<PlaceDetailsViewModel?> GetPublishedPlaceAsync(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"api/places/{placeId}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PlaceDetailsViewModel>(
                   cancellationToken: cancellationToken)
               ?? new PlaceDetailsViewModel();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlaceTourViewModel>> GetAvailableToursAsync(
        Guid placeId,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            $"api/places/{placeId}/tours",
            cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<PlaceTourViewModel>>(
                   cancellationToken: cancellationToken)
               ?? [];
    }

    private sealed class GovernorateApiResponse
    {
        public int GovernorateId { get; init; }
        public string Name { get; init; } = string.Empty;
    }

    private sealed class CategoryApiResponse
    {
        public int CategoryId { get; init; }
        public int? ParentCategoryId { get; init; }
        public string? ParentCategoryName { get; init; }
        public string Name { get; init; } = string.Empty;
    }
}
