using MaxRecept.Application.Common;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RecipeService(IRecipeRepository recipeRepository) : IRecipeService
{
    private readonly IRecipeRepository _recipeRepository = recipeRepository;

    public async Task<ViewRecipe> GetRecipeByIdAsync(int id)
    {
        var model = await _recipeRepository.GetRecipeByIdAsync(id);
		//if (model == null) kommer inte ihåg varför jag kommenterade bort det
		//{
		//	throw new NotFoundException($"Recipe with ID {id} not found.");
		//}

		// Placeholder image if no image has been uploaded
		if (!model.Images.Any())
		{
			model.Images.Add(new Image { Id = -1, Url = "no-image.jpg" });
		}

		return model;
    }

    public async Task<EditRecipe> GetEditRecipeByIdAsync(int id)
    {
        var model = await _recipeRepository.GetEditRecipeByIdAsync(id);
        return model;
    }

    public async Task UpdateRecipeAsync(EditRecipe model)
    {
        model.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.UpdateRecipeAsync(model);
    }
	
	public async Task AddRecipeAsync(EditRecipe model)
    {
        model.CreatedDateUtc = DateTime.UtcNow;
        await _recipeRepository.AddRecipeAsync(model);
    }

	public async Task<Unit?> GetUnitByIdAsync(int id)
	{
		var model = await _recipeRepository.GetUnitByIdAsync(id);
		return model;
	}
	
	public async Task<Ingredient?> GetIngredientByIdAsync(int id)
	{
		var model = await _recipeRepository.GetIngredientByIdAsync(id);
		return model;
	}

	public async Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term)
    {
        var dto = await _recipeRepository.IngredientAutocompleteAsync(term);
        return dto;
    }
    public async Task<IEnumerable<AutocompleteOption>> RecipeTagAutocomplete(string term)
    {
        var dto = await _recipeRepository.RecipeTagAutocompleteAsync(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term)
    {
        var dto = await _recipeRepository.RecipeAutocompleteAsync(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term)
    {
        var dto = await _recipeRepository.UnitAutocompleteAsync(term);
        return dto;
    }

    public async Task<IEnumerable<AutocompleteOption>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds)
    {
        var dto = await _recipeRepository.GetIngredientAutocompleteOptionsFromIngredientIds(ingredientIds);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds)
    {
        var dto = await _recipeRepository.GetRecipeTagAutocompleteOptionsFromRecipeTagIds(recipeTagIds);
        return dto;
    }

    public void LikeRecipe(int recipeId, string userId)
	{
		_recipeRepository.LikeRecipe(recipeId, userId);
	}
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		_recipeRepository.RemoveLikeFromRecipe(recipeId, userId);
	}
	public async Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		var res = await _recipeRepository.HasLikedRecipeAsync(recipeId, userId);
		return res;
	}
	public async Task<IEnumerable<RecipeSearchResult>> FilterRecipes(RecipeFilterParams recipeFilterParams)
	{
		var models = await _recipeRepository.FilterRecipesAsync(recipeFilterParams);

		foreach(var model in models)
		{
            if (model.Image == null)
            {
                model.Image = new Image { Id = -1, Url = "no-image.jpg" };
            }
        }

		return models;
	}
	public async Task<IEnumerable<Unit>> GetUnitsWithUnitType(UnitType unitType)
    {
		var models = await _recipeRepository.GetUnitsWithUnitTypeAsync(unitType);
		return models;
	}

    public void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null)
    {
        if (value < 1 || value > 5)
            throw new ArgumentException("Invalid rating. Must be between 1 and 5.");

        _recipeRepository.RateRecipe(recipeId, value, userId, ratingToReplace);
	}
    
    public void AddNoteToRecipe(int recipeId, string note, string? userId = null)
    {
        _recipeRepository.AddNoteToRecipe(recipeId, note, userId);
	}

    public void AddCommentToRecipe(Comment comment, int recipeId)
	{
        _recipeRepository.AddCommentToRecipe(comment, recipeId);
    }
    public async Task<RecipeRating> GetRecipeRating(int recipeId)
    {
        var res = await _recipeRepository.GetRecipeRating(recipeId);
        return res;
    }
    
    public async Task<PaginatedList<Ingredient>> GetIngredientsPagedAsync(int page, int pageSize)
    {
        var res = await _recipeRepository.GetIngredientsPagedAsync(page, pageSize);
        return res;
    }
}