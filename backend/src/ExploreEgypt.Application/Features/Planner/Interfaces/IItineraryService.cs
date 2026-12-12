using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Planner.DTOs;

namespace ExploreEgypt.Application.Features.Planner.Interfaces;

/// <summary>Creates, reads, updates and generates traveler itineraries.</summary>
public interface IItineraryService
{
    /// <summary>Creates an itinerary for the given traveler.</summary>
    /// <param name="userId">Identifier of the traveler taken from the access token.</param>
    /// <param name="request">The itinerary to create.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The created itinerary, or a validation failure.</returns>
    Task<Result<ItineraryDetailsDto>> CreateAsync(
        Guid userId,
        CreateItineraryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Returns every itinerary owned by the given traveler.</summary>
    /// <param name="userId">Identifier of the traveler taken from the access token.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The traveler's itineraries, newest first.</returns>
    Task<Result<IReadOnlyList<ItinerarySummaryDto>>> GetMyItinerariesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>Returns one itinerary to its owner or to an administrator.</summary>
    /// <param name="userId">Identifier of the caller taken from the access token.</param>
    /// <param name="isAdmin">Whether the caller holds the Admin role.</param>
    /// <param name="itineraryId">Identifier of the itinerary to read.</param>
    /// <param name="cancellationToken">Token used to cancel the query.</param>
    /// <returns>The itinerary, or a not found or forbidden failure.</returns>
    Task<Result<ItineraryDetailsDto>> GetByIdAsync(
        Guid userId,
        bool isAdmin,
        Guid itineraryId,
        CancellationToken cancellationToken = default);

    /// <summary>Replaces the details and stops of an itinerary owned by the given traveler.</summary>
    /// <param name="userId">Identifier of the traveler taken from the access token.</param>
    /// <param name="itineraryId">Identifier of the itinerary to update.</param>
    /// <param name="request">The new itinerary content.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The updated itinerary, or a failure describing why nothing changed.</returns>
    Task<Result<ItineraryDetailsDto>> UpdateAsync(
        Guid userId,
        Guid itineraryId,
        UpdateItineraryRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>Deletes an itinerary owned by the given traveler.</summary>
    /// <param name="userId">Identifier of the traveler taken from the access token.</param>
    /// <param name="itineraryId">Identifier of the itinerary to delete.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The identifier of the deleted itinerary, or a failure.</returns>
    Task<Result<Guid>> DeleteAsync(
        Guid userId,
        Guid itineraryId,
        CancellationToken cancellationToken = default);

    /// <summary>Builds a day-by-day plan from published places and saves it.</summary>
    /// <param name="userId">Identifier of the traveler taken from the access token.</param>
    /// <param name="request">The filters, duration and budget of the plan.</param>
    /// <param name="cancellationToken">Token used to cancel database operations.</param>
    /// <returns>The saved plan with the notes of the planner that produced it.</returns>
    Task<Result<GeneratedItineraryDto>> GenerateAsync(
        Guid userId,
        GenerateItineraryRequest request,
        CancellationToken cancellationToken = default);
}
