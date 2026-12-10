namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Describes the outcome of a place publication-state operation.</summary>
public enum PlacePublicationStatus
{
    /// <summary>The publication state was updated successfully.</summary>
    Updated,

    /// <summary>No place with the requested identifier exists.</summary>
    NotFound
}
