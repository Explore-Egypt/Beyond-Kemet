using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.PlaceFees.DTOs;

public class CreatePlaceFeeRequest
{
    [Required]
    public Guid PlaceId { get; set; }

    [Required]
    [StringLength(150)]
    public string FeeName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    [Required]
    [StringLength(3)]
    public string Currency { get; set; } = string.Empty;

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public bool IsActive { get; set; } = true;
}