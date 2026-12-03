using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.PlaceReviews.DTOs;

public class UpdatePlaceReviewRequest
{
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string Comment { get; set; } = string.Empty;
}