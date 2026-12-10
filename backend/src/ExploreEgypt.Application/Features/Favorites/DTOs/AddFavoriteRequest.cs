using System.ComponentModel.DataAnnotations;

namespace ExploreEgypt.Application.Features.Favorites.DTOs;

public class AddFavoriteRequest
{
    [Required]
    public Guid PlaceId { get; set; }
}