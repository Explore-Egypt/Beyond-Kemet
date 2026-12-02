using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Places.DTOs;

/// <summary>Contains the values used to create or replace a place fee.</summary>
public sealed class PlaceFeeRequest : IValidatableObject
{
    /// <summary>Name or visitor category for this fee.</summary>
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string FeeName { get; init; } = string.Empty;

    /// <summary>Fee amount, with no more than two decimal places.</summary>
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Amount { get; init; }

    /// <summary>Three-letter currency code.</summary>
    [Required]
    [RegularExpression("^[A-Za-z]{3}$")]
    public string Currency { get; init; } = string.Empty;

    /// <summary>First date on which the fee applies, if limited.</summary>
    public DateTime? ValidFrom { get; init; }

    /// <summary>Last date on which the fee applies, if limited.</summary>
    public DateTime? ValidTo { get; init; }

    /// <summary>Whether the fee should be considered active.</summary>
    public bool IsActive { get; init; } = true;

    /// <summary>Validates the fee date range and database decimal precision.</summary>
    /// <param name="validationContext">Context provided by the validation system.</param>
    /// <returns>Validation errors, if any.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ValidFrom.HasValue &&
            ValidTo.HasValue &&
            ValidTo.Value.Date < ValidFrom.Value.Date)
        {
            yield return new ValidationResult(
                "ValidTo must be on or after ValidFrom.",
                [nameof(ValidTo)]);
        }

        if (decimal.Round(Amount, 2) != Amount)
        {
            yield return new ValidationResult(
                "Amount cannot have more than two decimal places.",
                [nameof(Amount)]);
        }
    }
}
