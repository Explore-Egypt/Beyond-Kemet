using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class AssignFacilityToPlaceRequest
{
    [Required]
    public Guid PlaceId { get; set; }

    [Required]
    public Guid FacilityId { get; set; }

    public decimal? DistanceKm { get; set; }
}