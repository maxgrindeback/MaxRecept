using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IRecipeRepository
{
    public async Task<Domain.Models.Recipe?> GetRecipeByIdAsync(int id)
    {
		await using var context = contextFactory.CreateDbContext();
		var entity = await context.Recipes.Where(t => t.Id == id)
			.Include(t => t.RecipeIngredients)
				.ThenInclude(t => t.Unit)
			.Include(t => t.Instruction)
				.ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
					.ThenInclude(t => t.StepRecipeIngredients)
			.Include(t => t.Images)
			.Include(t => t.CreatedByUser)
			.AsSplitQuery()
			.FirstOrDefaultAsync();

        // Loading derived entities
        if (entity != null)
        {
            context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<IngredientAsIngredient>()
                .Include(t => t.Ingredient)
                .Load();

            context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<RecipeAsIngredient>()
                .Include(t => t.UsedRecipe)
                .Load();
        }

        var model = entity == null ? null : entity.Adapt<Domain.Models.Recipe>();
        return model;
    }

	public async Task<Domain.Models.Unit?> GetUnitByIdAsync(int id)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Units
			.FirstOrDefaultAsync(t => t.Id == id);

		var model = entity == null ? null : entity.Adapt<Domain.Models.Unit>();
		return model;
	}
	
	public async Task<Domain.Models.Ingredient?> GetIngredientByIdAsync(int id)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Ingredients
			.FirstOrDefaultAsync(t => t.Id == id);

		var model = entity == null ? null : entity.Adapt<Domain.Models.Ingredient>();
		return model;
	}

	public async Task<IEnumerable<AutocompleteOption>> IngredientAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Ingredients
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Recipes
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Units
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}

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

	public async Task<IEnumerable<Domain.Models.Recipe>> FilterRecipesAsync(RecipeFilterParams recipeFilterParams)
	{
		await using var context = contextFactory.CreateDbContext();
		var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
		var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var recipes = await context.Recipes
			.Where(r =>
				(string.IsNullOrWhiteSpace(recipeFilterParams.Query) || r.Name.ToLower().Contains(recipeFilterParams.Query.ToLower())) &&
                (!recipeFilterParams.OnlyLiked || context.UserRecipes.Any(ur => ur.UserId == userId && ur.RecipeId == r.Id)))
			.Include(t => t.Images)
			.ToListAsync();

		return recipes.Adapt<IEnumerable<Domain.Models.Recipe>>();
	}
	public async Task<IEnumerable<Domain.Models.Unit>> GetUnitsWithUnitTypeAsync(UnitType unitType)
	{
		await using var context = contextFactory.CreateDbContext();
		var entities = await context.Units.Where(t => t.Type == unitType)
			.ToListAsync();

		return entities.Adapt<IEnumerable<Domain.Models.Unit>>();
	}
}