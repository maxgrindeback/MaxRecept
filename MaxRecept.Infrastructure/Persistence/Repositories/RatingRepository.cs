using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RatingRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<RatingRepository> logger, AuthenticationStateProvider authenticationStateProvider) : IRatingRepository
{
    public void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null)
    {
        using var context = contextFactory.CreateDbContext();

        Rating? existingRating = null;

        if (userId == null)
        {
            if (ratingToReplace != null && ratingToReplace >= 1 && ratingToReplace <= 5)
            {
                // Not logged in and user has changed a previous rating. We'll just grab the first matching rating and change it
                existingRating = context.Ratings.FirstOrDefault(r => r.RecipeId == recipeId && r.UserId == null && r.Value == ratingToReplace);
            }
        }
        else
        {
            // Logged in
            existingRating = context.Ratings.FirstOrDefault(r => r.RecipeId == recipeId && r.UserId == userId);
        }

        if (existingRating != null)
        {
            existingRating.Value = value;
        }
        else
        {
            var entity = new Rating
            {
                RecipeId = recipeId,
                UserId = userId,
                Value = value
            };

            context.Ratings.Add(entity);
        }
        context.SaveChanges();
    }
    public async Task<RecipeRatingDto> GetRecipeRating(int recipeId)
    {
        using var context = contextFactory.CreateDbContext();
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = context.Ratings
            .Where(t => t.RecipeId == recipeId && t.Value >= 1 && t.Value <= 5)
            .GroupBy(t => t.RecipeId)
            .Select(g => new
            {
                Rating = g.Average(t => t.Value),
                NumberOfRatings = g.Count(),
                UserRating = g.Where(t => t.UserId == userId).Select(t => t.Value).FirstOrDefault()
            })
            .FirstOrDefault();

        var recipeRating = new RecipeRatingDto
        {
            Rating = query?.Rating ?? 0,
            NumberOfRatings = query?.NumberOfRatings ?? 0,
            UserRating = query?.UserRating ?? 0
        };

        return recipeRating;
    }
}