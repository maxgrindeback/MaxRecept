using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class UserRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<UserRepository> logger) : IUserRepository
{
    public async Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId)
    {
        await using var context = contextFactory.CreateDbContext();

        var userData = await context.Recipes
            .Where(r => r.Id == recipeId)
            .Select(r => new ApplicationUserDto
            {
                Id = r.CreatedByUser.Id,
                UserName = r.CreatedByUser.UserName ?? "",
                ProfilePictureUrl = r.CreatedByUser.ProfilePictureUrl,
                NumberOfRecipes = context.Recipes.Count(rr => rr.CreatedByUserId == r.CreatedByUserId),
                NumberOfRatings = context.Ratings.Count(rr => rr.Recipe.CreatedByUserId == r.CreatedByUserId && rr.Value >= 1 && rr.Value <= 5),
                AverageRating = (decimal?)context.Ratings
                    .Where(rr => rr.Recipe.CreatedByUserId == r.CreatedByUserId && rr.Value >= 1 && rr.Value <= 5)
                    .Average(rr => (double?)rr.Value) ?? 0
            })
            .FirstOrDefaultAsync();

        return userData;
    }

    public async Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId)
	{
        try
        {
            await using var context = contextFactory.CreateDbContext();

            var entity = await context.Users.FirstOrDefaultAsync(t => t.Id == userId);

            if (entity == null) return null;

            var userRecipes = context.Recipes
                                     .Where(t => t.CreatedByUserId == userId)
                                     .Adapt<IEnumerable<RecipeSearchResultDto>>();

            return new PublicUserInfoDto
            {
                UserName = entity.UserName ?? string.Empty,
                ProfilePictureUrl = entity.ProfilePictureUrl,
                UserRecipes = userRecipes
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving public user info for ID '{UserId}'.", userId);
            return null;
        }
    }
    
    public async Task<ApplicationUserDto?> GetUserAsync(string userId)
	{
        try
        {
            await using var context = contextFactory.CreateDbContext();

            var entity = await context.Users.FirstOrDefaultAsync(t => t.Id == userId);

            return entity.Adapt<ApplicationUserDto>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving user with ID '{UserId}'.", userId);
            return null;
        }
    }
    
    public async Task<EditApplicationUserDto?> GetEditUserAsync(string userId)
	{
        try
        {
            await using var context = contextFactory.CreateDbContext();

            var entity = await context.Users.FirstOrDefaultAsync(t => t.Id == userId);

            return entity.Adapt<EditApplicationUserDto>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving user with ID '{UserId}'.", userId);
            return null;
        }
    }
}