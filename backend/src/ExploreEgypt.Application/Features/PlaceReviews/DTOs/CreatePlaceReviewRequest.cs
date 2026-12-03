using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.PlaceReviews.DTOs;

public class CreatePlaceReviewRequest
{
    [Required]
    public Guid PlaceId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string Comment { get; set; } = string.Empty;
}