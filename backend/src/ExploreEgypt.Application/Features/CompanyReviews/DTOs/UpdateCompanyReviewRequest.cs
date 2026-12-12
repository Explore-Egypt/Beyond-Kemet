using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.CompanyReviews.DTOs;

public class UpdateCompanyReviewRequest
{
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; } = string.Empty;
}
