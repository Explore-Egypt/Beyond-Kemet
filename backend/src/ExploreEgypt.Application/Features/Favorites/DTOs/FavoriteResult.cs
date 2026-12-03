namespace ExploreEgypt.Application.Features.Favorites.DTOs;

public class FavoriteResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public FavoriteDto? Favorite { get; set; }

    public static FavoriteResult Success(FavoriteDto favorite, string message)
        => new() { Succeeded = true, Message = message, Favorite = favorite };

    public static FavoriteResult Failure(string message)
        => new() { Succeeded = false, Message = message };
}