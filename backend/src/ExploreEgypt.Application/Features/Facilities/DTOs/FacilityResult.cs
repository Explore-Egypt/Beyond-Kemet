namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class FacilityResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public FacilityDto? Facility { get; set; }

    public static FacilityResult Success(FacilityDto facility, string message)
        => new() { Succeeded = true, Message = message, Facility = facility };

    public static FacilityResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}