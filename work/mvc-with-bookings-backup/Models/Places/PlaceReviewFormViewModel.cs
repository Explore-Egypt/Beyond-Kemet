using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Mvc.Models.Places;

/// <summary>Traveler input for creating a place review.</summary>
public sealed class PlaceReviewFormViewModel
{
    /// <summary>Place being reviewed.</summary>
    [Required]
    public Guid PlaceId { get; set; }

    /// <summary>Rating between one and five.</summary>
    [Range(1, 5)]
    public int Rating { get; set; }

    /// <summary>Optional review text.</summary>
    [StringLength(2000)]
    public string Comment { get; set; } = string.Empty;
}
