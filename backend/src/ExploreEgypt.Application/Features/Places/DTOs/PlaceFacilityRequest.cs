using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the facility and optional distance to link to a place.</summary>
public sealed class PlaceFacilityRequest : IValidatableObject
{
    /// <summary>Identifier of the facility to link to the place.</summary>
    public Guid FacilityId { get; init; }

    /// <summary>Distance from the place to the facility in kilometers, if known.</summary>
    [Range(typeof(decimal), "0", "999999.99")]
    public decimal? DistanceKm { get; init; }

    /// <summary>Validates the facility identifier and distance precision.</summary>
    /// <param name="validationContext">Context provided by the validation system.</param>
    /// <returns>Validation errors, if any.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FacilityId == Guid.Empty)
        {
            yield return new ValidationResult(
                "FacilityId must be a non-empty identifier.",
                [nameof(FacilityId)]);
        }

        if (DistanceKm.HasValue && decimal.Round(DistanceKm.Value, 2) != DistanceKm.Value)
        {
            yield return new ValidationResult(
                "DistanceKm cannot have more than two decimal places.",
                [nameof(DistanceKm)]);
        }
    }
}
