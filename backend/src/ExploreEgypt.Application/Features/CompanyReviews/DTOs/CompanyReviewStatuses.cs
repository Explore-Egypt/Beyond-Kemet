namespace ExploreEgypt.Application.Features.CompanyReviews.DTOs;

public static class CompanyReviewStatuses
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";

    public static bool IsValid(string? status)
    {
        return status == Pending || status == Approved || status == Rejected;
    }
}