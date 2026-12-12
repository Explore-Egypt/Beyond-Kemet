namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class PlaceFacilityDto
{
    public Guid PlaceFacilityId { get; set; }
    public Guid PlaceId { get; set; }
    public string? PlaceName { get; set; }
    public Guid FacilityId { get; set; }
    public string? FacilityName { get; set; }
    public decimal? DistanceKm { get; set; }
}