using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.PlaceReviews.DTOs;

public class UpdatePlaceReviewStatusRequest
{
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;
}