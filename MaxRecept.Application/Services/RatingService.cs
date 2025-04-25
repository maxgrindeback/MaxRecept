using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RatingService(IRatingRepository ratingRepository) : IRatingService
{
    private readonly IRatingRepository _ratingRepository = ratingRepository;

    public void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null)
    {
        if (value < 1 || value > 5)
            throw new ArgumentException("Invalid rating. Must be between 1 and 5.");

        _ratingRepository.RateRecipe(recipeId, value, userId, ratingToReplace);
    }
    public async Task<RecipeRating> GetRecipeRating(int recipeId)
    {
        var res = await _ratingRepository.GetRecipeRating(recipeId);
        return res;
    }
}