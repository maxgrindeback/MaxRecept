using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class UserRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<UserRepository> logger) : IUserRepository
{
    public async Task<PublicUserInfo?> GetPublicUserInfo(string userId)
	{
        try
        {
            await using var context = contextFactory.CreateDbContext();

            var entity = await context.Users.FirstOrDefaultAsync(t => t.Id == userId);

            if (entity == null) return null;

            var userRecipes = context.Recipes
                                     .Where(t => t.CreatedByUserId == userId)
                                     .Adapt<IEnumerable<Domain.Models.RecipeSearchResult>>();

            return new PublicUserInfo
            {
                UserName = entity.UserName ?? string.Empty,
                UserRecipes = userRecipes
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving public user info for ID '{UserId}'.", userId);
            return null;
        }
    }
}