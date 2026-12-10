namespace ExploreEgypt.Application.Features.PlaceFees.DTOs;

public class PlaceFeeDto
{
    public Guid PlaceFeeId { get; set; }
    public Guid PlaceId { get; set; }
    public string? PlaceName { get; set; }
    public string FeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
}