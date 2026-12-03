namespace ExploreEgypt.Application.Features.CompanyReviews.DTOs;

public class CompanyReviewResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public CompanyReviewDto? Review { get; set; }

    public static CompanyReviewResult Success(CompanyReviewDto review, string message)
        => new() { Succeeded = true, Message = message, Review = review };

    public static CompanyReviewResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}