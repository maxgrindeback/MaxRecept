using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly ApplicationDbContext _context;

    public RecipeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Models.Recipe?> GetRecipeById(int id)
    {
        var entity = await _context.Recipes.Where(t => t.Id == id)
			.Include(t => t.RecipeIngredients)
				.ThenInclude(t => t.Unit)
			.Include(t => t.Instruction)
				.ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
					.ThenInclude(t => t.StepRecipeIngredients)
			.Include(t => t.Images)
			.AsSplitQuery()
			.FirstOrDefaultAsync();

        // Loading derived entities
        if (entity != null)
        {
            _context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<IngredientAsIngredient>()
                .Include(t => t.Ingredient)
                .Load();

            _context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<RecipeAsIngredient>()
                .Include(t => t.UsedRecipe)
                .Load();
        }

        var model = entity == null ? null : entity.Adapt<Domain.Models.Recipe>();
        return model;
    }

	public async Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term)
	{
		var options = await _context.Ingredients
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term)
	{
		var options = await _context.Recipes
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term)
	{
		var options = await _context.Units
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
		var entity = new UserRecipe
		{
			RecipeId = recipeId,
			UserId = userId
		};

		_context.UserRecipes.Add(entity);
		_context.SaveChanges();
	}

	/// <summary>
	/// Removes a relation between a user and a recipe, indicating that the user no longer likes the recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		var entity = _context.UserRecipes.FirstOrDefault(t => t.RecipeId == recipeId && t.UserId == userId);

		if (entity != null)
		{
			_context.UserRecipes.Remove(entity);
			_context.SaveChanges();
		}
	}

	/// <summary>
	/// Checks if a user has liked a recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	/// <returns>true if user has liked the recipe.</returns>
	public Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		return _context.UserRecipes.Where(t => t.RecipeId == recipeId && t.UserId == userId)
			.AnyAsync();
	}

	public async Task<IEnumerable<Domain.Models.Recipe>> SearchRecipes(string q)
	{
		var recipes = await _context.Recipes
			.Where(t => t.Name.ToLower().Contains(q.ToLower()))
			.Include(t => t.Images)
			.ToListAsync();

		return recipes.Adapt<IEnumerable<Domain.Models.Recipe>>();
	}

}