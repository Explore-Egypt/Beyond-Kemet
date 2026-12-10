namespace ExploreEgypt.Application.Features.Facilities.DTOs;

public class FacilityTypeResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public FacilityTypeDto? FacilityType { get; set; }

    public static FacilityTypeResult Success(FacilityTypeDto facilityType, string message)
        => new() { Succeeded = true, Message = message, FacilityType = facilityType };

    public static FacilityTypeResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}
