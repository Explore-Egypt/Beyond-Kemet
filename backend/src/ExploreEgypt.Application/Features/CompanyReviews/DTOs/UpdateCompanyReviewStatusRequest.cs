using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.CompanyReviews.DTOs;

public class UpdateCompanyReviewStatusRequest
{
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;
}