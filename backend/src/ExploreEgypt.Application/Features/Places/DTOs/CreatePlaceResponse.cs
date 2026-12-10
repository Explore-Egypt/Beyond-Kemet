namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Identifies a newly created unpublished place draft.</summary>
public sealed class CreatePlaceResponse
{
    /// <summary>Unique identifier assigned to the new place.</summary>
    public Guid PlaceId { get; init; }

    /// <summary>Indicates whether the place is publicly visible.</summary>
    public bool IsPublished { get; init; }
}
