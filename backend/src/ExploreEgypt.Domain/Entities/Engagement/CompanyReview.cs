using ExploreEgypt.Domain.Entities.Marketplace;

using ExploreEgypt.Domain.Common;


namespace ExploreEgypt.Domain.Entities.Engagement;

public class CompanyReview : ISoftDeletable
{
    public Guid ReviewId { get; set; }

    public Guid CompanyId { get; set; }

    public Guid UserId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public Company Company { get; set; } = null!;
}