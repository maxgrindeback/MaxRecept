using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IRatingRepository
{
    void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null);
    Task<RecipeRatingDto> GetRecipeRating(int recipeId);
}