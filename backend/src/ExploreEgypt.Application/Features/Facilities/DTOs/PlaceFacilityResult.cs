namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class PlaceFacilityResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public PlaceFacilityDto? PlaceFacility { get; set; }

    public static PlaceFacilityResult Success(PlaceFacilityDto placeFacility, string message)
        => new() { Succeeded = true, Message = message, PlaceFacility = placeFacility };

    public static PlaceFacilityResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}