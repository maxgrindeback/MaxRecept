using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class UserRecipeRelationRepository(ApplicationDbContext context) : IUserRecipeRelationRepository
{
	private readonly ApplicationDbContext _context = context;

	/// <summary>
	/// Adds a relation between a user and a recipe, indicating that the user liked the recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	public void LikeRecipe(int recipeId, string userId)
	{
		var entity = new UserRecipeRelation
		{
			RecipeId = recipeId,
			UserId = userId
		};

		_context.UserRecipeRelations.Add(entity);
		_context.SaveChanges();
	}

	/// <summary>
	/// Removes a relation between a user and a recipe, indicating that the user no longer likes the recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		var entity = _context.UserRecipeRelations.FirstOrDefault(t => t.RecipeId == recipeId && t.UserId == userId);

		if (entity != null)
		{
			_context.UserRecipeRelations.Remove(entity);
			_context.SaveChanges();
		}
	}

	public Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		return _context.UserRecipeRelations.Where(t => t.RecipeId == recipeId && t.UserId == userId)
										   .AnyAsync();
	}
}