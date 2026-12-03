namespace ExploreEgypt.Application.Features.PlaceReviews.DTOs;

public class PlaceReviewDto
{
    public Guid ReviewId { get; set; }
    public Guid PlaceId { get; set; }
    public string? PlaceName { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}