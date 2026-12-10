namespace ExploreEgypt.Application.Features.PlaceFees.DTOs;

public class PlaceFeeResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public PlaceFeeDto? PlaceFee { get; set; }

    public static PlaceFeeResult Success(PlaceFeeDto placeFee, string message)
        => new() { Succeeded = true, Message = message, PlaceFee = placeFee };

    public static PlaceFeeResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}