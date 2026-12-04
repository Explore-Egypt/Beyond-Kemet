using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains a replacement distance for a place-facility link.</summary>
public sealed class UpdatePlaceFacilityRequest : IValidatableObject
{
    /// <summary>Distance from the place to the facility in kilometers, if known.</summary>
    [Range(typeof(decimal), "0", "999999.99")]
    public decimal? DistanceKm { get; init; }

    /// <summary>Validates the distance precision against the database column.</summary>
    /// <param name="validationContext">Context provided by the validation system.</param>
    /// <returns>Validation errors, if any.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DistanceKm.HasValue && decimal.Round(DistanceKm.Value, 2) != DistanceKm.Value)
        {
            yield return new ValidationResult(
                "DistanceKm cannot have more than two decimal places.",
                [nameof(DistanceKm)]);
        }
    }
}
