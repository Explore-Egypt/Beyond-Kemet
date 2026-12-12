using ExploreEgypt.Domain.Entities.Engagement;
using ExploreEgypt.Domain.Common;
namespace ExploreEgypt.Domain.Entities.Marketplace;

public class Company : ISoftDeletable
{
    public Guid CompanyId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string LicenseNumber { get; set; } = string.Empty;

    public CompanyVerificationStatus VerificationStatus { get; set; }
        = CompanyVerificationStatus.Pending;

    public Guid? ReviewedByUserId { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public ICollection<CompanyMember> Members { get; set; }
        = new List<CompanyMember>();

    public ICollection<Tour> Tours { get; set; }
        = new List<Tour>();

    public ICollection<CompanyReview> Reviews { get; set; }
        = new List<CompanyReview>();

    public ICollection<CompanyDocument> Documents { get; set; }
        = new List<CompanyDocument>();
}
