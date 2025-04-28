using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class LikeRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : ILikeRepository
{
    /// <summary>
    /// Adds a relation between a user and a recipe, indicating that the user liked the recipe.
    /// </summary>
    /// <param name="recipeId">Id of the recipe.</param>
    /// <param name="userId">Id of the user.</param>
    public void LikeRecipe(int recipeId, string userId)
	{
		using var context = contextFactory.CreateDbContext();
		var entity = new UserRecipe
		{
			RecipeId = recipeId,
			UserId = userId
		};

		context.UserRecipes.Add(entity);
		context.SaveChanges();
	}

	/// <summary>
	/// Removes a relation between a user and a recipe, indicating that the user no longer likes the recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		using var context = contextFactory.CreateDbContext();
		var entity = context.UserRecipes.FirstOrDefault(t => t.RecipeId == recipeId && t.UserId == userId);

		if (entity != null)
		{
			context.UserRecipes.Remove(entity);
			context.SaveChanges();
		}
	}

	/// <summary>
	/// Checks if a user has liked a recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	/// <returns>true if user has liked the recipe.</returns>
	public async Task<bool> HasLikedRecipeAsync(int recipeId, string userId)
	{
		await using var context = contextFactory.CreateDbContext();
		var res = await context.UserRecipes.Where(t => t.RecipeId == recipeId && t.UserId == userId)
			.AnyAsync();

		return res;
	}
}