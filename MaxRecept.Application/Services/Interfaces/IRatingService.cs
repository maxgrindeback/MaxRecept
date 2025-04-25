using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IRatingService
{
    void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null);
    Task<RecipeRatingDto> GetRecipeRating(int recipeId);
}