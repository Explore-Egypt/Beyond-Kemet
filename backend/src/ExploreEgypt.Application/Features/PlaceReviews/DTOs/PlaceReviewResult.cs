namespace ExploreEgypt.Application.Features.PlaceReviews.DTOs;

public class PlaceReviewResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public PlaceReviewDto? Review { get; set; }

    public static PlaceReviewResult Success(PlaceReviewDto review, string message)
        => new() { Succeeded = true, Message = message, Review = review };

    public static PlaceReviewResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}