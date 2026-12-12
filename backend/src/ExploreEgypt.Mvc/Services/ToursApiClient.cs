using System.Net;
using System.Net.Http.Json;
using System.Globalization;
using Microsoft.AspNetCore.WebUtilities;
using ExploreEgypt.Mvc.Models.Tours;

namespace ExploreEgypt.Mvc.Services;

/// <summary>HTTP client for public tour catalog and itinerary endpoints.</summary>
public sealed class ToursApiClient : IToursApiClient
{
    private readonly HttpClient _httpClient;
    private readonly IPlacesApiClient _placesApiClient;

    /// <summary>Creates the tours client.</summary>
    /// <param name="httpClient">HTTP client configured for the Explore Egypt API.</param>
    /// <param name="placesApiClient">Places client used to resolve itinerary stop names.</param>
    public ToursApiClient(HttpClient httpClient, IPlacesApiClient placesApiClient)
    {
        _httpClient = httpClient;
        _placesApiClient = placesApiClient;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PublicTourViewModel>> GetPublishedToursAsync(
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            "api/companies/tours/published",
            cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<PublicTourViewModel>>(
                   cancellationToken: cancellationToken)
               ?? [];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PublicTourOfferViewModel>> SearchPublicTourOffersAsync(
        TourSearchFilters filters,
        CancellationToken cancellationToken)
    {
        var query = new Dictionary<string, string?>();
        if (filters.MinPrice.HasValue) query["minPrice"] = filters.MinPrice.Value.ToString(CultureInfo.InvariantCulture);
        if (filters.MaxPrice.HasValue) query["maxPrice"] = filters.MaxPrice.Value.ToString(CultureInfo.InvariantCulture);
        if (filters.MinPrice.HasValue || filters.MaxPrice.HasValue) query["currency"] = filters.Currency;
        if (filters.DepartureFrom.HasValue) query["departureFrom"] = filters.DepartureFrom.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (filters.DepartureTo.HasValue) query["departureTo"] = filters.DepartureTo.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (filters.GovernorateId.HasValue) query["governorateId"] = filters.GovernorateId.Value.ToString(CultureInfo.InvariantCulture);

        var uri = QueryHelpers.AddQueryString("api/public/tours/search", query);
        using var response = await _httpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<PublicTourOfferViewModel>>(cancellationToken: cancellationToken) ?? [];
    }

    /// <inheritdoc />
    public async Task<TourDetailsPageViewModel?> GetPublishedTourAsync(
        Guid tourId,
        CancellationToken cancellationToken)
    {
        using var tourResponse = await _httpClient.GetAsync(
            $"api/companies/tours/{tourId}",
            cancellationToken);
        if (tourResponse.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        tourResponse.EnsureSuccessStatusCode();
        var tour = await tourResponse.Content.ReadFromJsonAsync<PublicTourViewModel>(
            cancellationToken: cancellationToken);
        if (tour is null || !tour.IsPublished)
        {
            return null;
        }

        var stopsTask = ReadListAsync<TourStopApiResponse>(
            $"api/public/tours/{tourId}/stops",
            cancellationToken);
        var departuresTask = ReadListAsync<TourDepartureViewModel>(
            $"api/public/tours/{tourId}/departures",
            cancellationToken);
        await Task.WhenAll(stopsTask, departuresTask);
        var stopResponses = await stopsTask;
        var departures = await departuresTask;

        var placeTasks = stopResponses
            .OrderBy(stop => stop.StopOrder)
            .Select(async stop =>
            {
                var place = await _placesApiClient.GetPublishedPlaceAsync(
                    stop.PlaceId,
                    cancellationToken);
                return new TourStopViewModel
                {
                    PlaceId = stop.PlaceId,
                    StopOrder = stop.StopOrder,
                    PlaceName = place?.Name ?? "Tour stop",
                    GovernorateName = place?.GovernorateName ?? string.Empty
                };
            });
        var stops = await Task.WhenAll(placeTasks);

        return new TourDetailsPageViewModel
        {
            TourId = tour.TourId,
            CompanyId = tour.CompanyId,
            Title = tour.Title,
            Description = tour.Description,
            PricePerPerson = tour.PricePerPerson,
            Currency = tour.Currency,
            DurationDays = tour.DurationDays,
            IsPublished = tour.IsPublished,
            Stops = stops,
            Departures = departures,
            HasPartialData = stops.Any(stop => stop.PlaceName == "Tour stop")
        };
    }

    private async Task<List<T>> ReadListAsync<T>(
        string requestUri,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<T>>(
                   cancellationToken: cancellationToken)
               ?? [];
    }

    private sealed class TourStopApiResponse
    {
        public Guid PlaceId { get; init; }
        public int StopOrder { get; init; }
    }
}
