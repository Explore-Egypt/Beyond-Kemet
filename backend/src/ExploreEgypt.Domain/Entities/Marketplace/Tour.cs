using ExploreEgypt.Domain.Entities.Catalog;
using ExploreEgypt.Domain.Common;
namespace ExploreEgypt.Domain.Entities.Marketplace;

public class Tour : ISoftDeletable
{
    public Guid TourId { get; set; }

    public Guid CompanyId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal PricePerPerson { get; set; }

    public string Currency { get; set; } = string.Empty;

    public int DurationDays { get; set; }

    public bool IsPublished { get; set; }
    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }
    public Company Company { get; set; } = null!;
    

    public ICollection<TourStop> Stops { get; set; }
        = new List<TourStop>();

    public ICollection<Departure> Departures { get; set; }
        = new List<Departure>();
}