namespace ExploreEgypt.Application.Features.Favorites.DTOs;

public class FavoriteDto
{
    public Guid PlaceId { get; set; }
    public string? PlaceName { get; set; }
    public DateTime CreatedAt { get; set; }
}