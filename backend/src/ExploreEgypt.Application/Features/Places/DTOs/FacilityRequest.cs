using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the information used to create or update a facility.</summary>
public sealed class FacilityRequest : IValidatableObject
{
    /// <summary>Identifier of the facility type.</summary>
    [Range(1, int.MaxValue)]
    public int FacilityTypeId { get; init; }

    /// <summary>Name of the facility.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>Street address or location description.</summary>
    [Required(AllowEmptyStrings = true)]
    [StringLength(500)]
    public string Address { get; init; } = string.Empty;

    /// <summary>Latitude in decimal degrees, when known.</summary>
    [Range(typeof(decimal), "-90", "90")]
    public decimal? Latitude { get; init; }

    /// <summary>Longitude in decimal degrees, when known.</summary>
    [Range(typeof(decimal), "-180", "180")]
    public decimal? Longitude { get; init; }

    /// <summary>Validates paired coordinates and database coordinate precision.</summary>
    /// <param name="validationContext">Context provided by the validation system.</param>
    /// <returns>Validation errors, if any.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Latitude.HasValue != Longitude.HasValue)
        {
            yield return new ValidationResult(
                "Latitude and Longitude must either both be provided or both be omitted.",
                [nameof(Latitude), nameof(Longitude)]);
        }

        if (Latitude.HasValue && decimal.Round(Latitude.Value, 6) != Latitude.Value)
        {
            yield return new ValidationResult(
                "Latitude cannot have more than six decimal places.",
                [nameof(Latitude)]);
        }

        if (Longitude.HasValue && decimal.Round(Longitude.Value, 6) != Longitude.Value)
        {
            yield return new ValidationResult(
                "Longitude cannot have more than six decimal places.",
                [nameof(Longitude)]);
        }
    }
}
