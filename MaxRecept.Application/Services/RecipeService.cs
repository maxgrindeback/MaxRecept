using Mapster;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RecipeService(IRecipeRepository recipeRepository) : IRecipeService
{
    private readonly IRecipeRepository _recipeRepository = recipeRepository;

    public async Task<RecipeViewModel> GetRecipeByIdAsync(int id)
    {
        var model = await _recipeRepository.GetRecipeById(id);
        var viewModel = model.Adapt<RecipeViewModel>();
        return viewModel;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term)
    {
        var dto = await _recipeRepository.IngredientAutocomplete(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term)
    {
        var dto = await _recipeRepository.RecipeAutocomplete(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term)
    {
        var dto = await _recipeRepository.UnitAutocomplete(term);
        return dto;
    }

	public void LikeRecipe(int recipeId, string userId)
	{
		_recipeRepository.LikeRecipe(recipeId, userId);
		return;
	}
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		_recipeRepository.RemoveLikeFromRecipe(recipeId, userId);
		return;
	}
	public async Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		return await _recipeRepository.HasLikedRecipe(recipeId, userId);
	}
	public async Task<IEnumerable<RecipeViewModel>> FilterRecipes(RecipeFilterParams recipeFilterParams)
	{
		var models = await _recipeRepository.FilterRecipes(recipeFilterParams);
		var viewModels = models.Adapt<IEnumerable<RecipeViewModel>>();
		return viewModels;
	}
	public async Task<IEnumerable<UnitViewModel>> GetUnitsWithUnitType(UnitType unitType)
    {
		var models = await _recipeRepository.GetUnitsWithUnitType(unitType);
		var viewModels = models.Adapt<IEnumerable<UnitViewModel>>();
		return viewModels;
	}

}
