using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Planner.DTOs;

namespace ExploreEgypt.Application.Features.Planner.Interfaces;

/// <summary>
/// The optional AI layer of the planner. An implementation only receives candidate
/// places and returns a day-by-day plan; it never reads or writes the database.
/// </summary>
public interface IAiTravelPlannerProvider
{
    /// <summary>Gets the name of the provider, shown with every generated plan.</summary>
    string ProviderName { get; }

    /// <summary>Builds a plan from the candidates and constraints it is given.</summary>
    /// <param name="request">The candidates and the traveler's constraints.</param>
    /// <param name="cancellationToken">Token used to cancel the work.</param>
    /// <returns>The plan, or a failure when no plan can be built.</returns>
    Task<Result<AiItineraryPlan>> BuildPlanAsync(
        AiItineraryPlanRequest request,
        CancellationToken cancellationToken = default);
}
