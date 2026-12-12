using ExploreEgypt.Application.Common.Results;
using ExploreEgypt.Application.Features.Planner.DTOs;
using ExploreEgypt.Application.Features.Planner.Interfaces;

namespace ExploreEgypt.Infrastructure.Features.Planner;

/// <summary>
/// The planner that ships by default: no API key, no network call, no cost.
/// It spreads the candidate places the service loaded from the database over
/// the requested number of days, keeps the entry fees inside the budget, and
/// never repeats a place.
///
/// =====================================================================
/// REAL AI PROVIDER PLUG-IN POINT
/// ---------------------------------------------------------------------
/// To switch to OpenAI or Gemini, add one class in this folder that
/// implements IAiTravelPlannerProvider and calls the provider with
/// HttpClient (System.Net.Http is part of the framework, so no new NuGet
/// package is needed). Give it the candidate list it receives and return
/// the plan in the same AiItineraryPlan shape. Then register that class
/// instead of RuleBasedTravelPlannerProvider in
/// ExploreEgypt.Infrastructure/DependencyInjection.cs.
/// Nothing else changes: ItineraryService only knows the interface, and it
/// re-checks the plan (unknown places, duplicates, day ranges) before saving.
/// =====================================================================
/// </summary>
public class RuleBasedTravelPlannerProvider : IAiTravelPlannerProvider
{
    /// <summary>Gets the name of the provider, shown with every generated plan.</summary>
    public string ProviderName => "RuleBasedFallback";

    public Task<Result<AiItineraryPlan>> BuildPlanAsync(
        AiItineraryPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        var candidates = request.Candidates ?? new List<AiPlaceCandidate>();

        if (candidates.Count == 0)
        {
            return Task.FromResult(Result<AiItineraryPlan>.Failure(
                "No candidate places were supplied."));
        }

        var days = Math.Max(1, request.DurationDays);
        var maxPerDay = Math.Max(1, request.MaxPlacesPerDay);
        var slotLimit = days * maxPerDay;

        // Hidden gems first, then the lowest entry fee, then the name, so the
        // same filters always produce the same plan.
        var ordered = candidates
            .OrderByDescending(c => c.IsHiddenGem)
            .ThenBy(c => c.EntryCost)
            .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var selected = new List<AiPlaceCandidate>();
        var estimatedCost = 0m;

        foreach (var candidate in ordered)
        {
            if (selected.Count >= slotLimit)
                break;

            var cost = candidate.EntryCost < 0m ? 0m : candidate.EntryCost;

            if (request.Budget is decimal budget &&
                estimatedCost + cost > budget)
            {
                continue;
            }

            selected.Add(candidate);
            estimatedCost += cost;
        }

        if (selected.Count == 0)
        {
            return Task.FromResult(Result<AiItineraryPlan>.Failure(
                "No place fits this budget. Raise the budget or remove a filter."));
        }

        var notes = new List<string>();
        var remaining = new List<AiPlaceCandidate>(selected);
        var items = new List<AiItineraryPlanItem>();

        var perDay = selected.Count / days;
        var extraDays = selected.Count % days;

        for (var day = 0; day < days; day++)
        {
            var target = perDay + (day < extraDays ? 1 : 0);
            var today = new List<AiPlaceCandidate>();

            while (today.Count < target && remaining.Count > 0)
            {
                // Keep stops in a day geographically close using their coordinates.
                var index = today.Count == 0
                    ? 0
                    : Enumerable.Range(0, remaining.Count)
                        .OrderBy(candidateIndex => DistanceKm(today[^1], remaining[candidateIndex]))
                        .First();

                today.Add(remaining[index]);
                remaining.RemoveAt(index);
            }

            if (today.Count == 0)
            {
                notes.Add($"Day {day + 1} has no stops: not enough matching places to fill it.");
                continue;
            }

            for (var order = 0; order < today.Count; order++)
            {
                items.Add(new AiItineraryPlanItem
                {
                    PlaceId = today[order].PlaceId,
                    DayNumber = day + 1,
                    ItemOrder = order + 1,
                    Notes = BuildNote(today[order])
                });
            }
        }

        notes.Insert(0,
            $"Selected {selected.Count} of {candidates.Count} published places.");

        notes.Add(request.Budget is decimal tripBudget
            ? $"Estimated entry fees {estimatedCost:0.##} EGP of the {tripBudget:0.##} EGP budget."
            : $"Estimated entry fees {estimatedCost:0.##} EGP (no budget limit was set).");

        var area = string.IsNullOrWhiteSpace(request.AreaPreference)
            ? "Egypt"
            : request.AreaPreference.Trim();

        var title = string.IsNullOrWhiteSpace(request.Title)
            ? $"Trip plan - {days} days in {area}"
            : request.Title.Trim();

        return Task.FromResult(Result<AiItineraryPlan>.Success(
            new AiItineraryPlan
            {
                Title = title,
                Items = items,
                Notes = notes
            },
            "Plan built."));
    }

    private static string BuildNote(AiPlaceCandidate place)
    {
        var note =
            $"{place.CategoryName} in {place.GovernorateName}. " +
            $"Estimated entry {place.EntryCost:0.##} EGP.";

        if (place.IsHiddenGem)
            note += " Hidden gem.";

        if (!string.IsNullOrWhiteSpace(place.Description))
        {
            var description = place.Description.Trim();

            if (description.Length > 300)
                description = description[..300] + "...";

            note += " " + description;
        }

        return note.Length > 1000 ? note[..1000] : note;
    }

    private static double DistanceKm(AiPlaceCandidate first, AiPlaceCandidate second)
    {
        const double earthRadiusKm = 6371d;
        static double ToRadians(double degrees) => degrees * Math.PI / 180d;
        var latitudeDelta = ToRadians((double)(second.Latitude - first.Latitude));
        var longitudeDelta = ToRadians((double)(second.Longitude - first.Longitude));
        var a = Math.Pow(Math.Sin(latitudeDelta / 2), 2) +
                Math.Cos(ToRadians((double)first.Latitude)) * Math.Cos(ToRadians((double)second.Latitude)) *
                Math.Pow(Math.Sin(longitudeDelta / 2), 2);
        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
}
