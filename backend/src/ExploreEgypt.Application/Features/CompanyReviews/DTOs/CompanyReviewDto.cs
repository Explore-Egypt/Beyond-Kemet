namespace ExploreEgypt.Application.Features.CompanyReviews.DTOs;

public class CompanyReviewDto
{
    public Guid ReviewId { get; set; }
    public Guid CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}