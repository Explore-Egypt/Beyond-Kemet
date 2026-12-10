namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class FacilityDto
{
    public Guid FacilityId { get; set; }
    public int FacilityTypeId { get; set; }
    public string? FacilityTypeName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}