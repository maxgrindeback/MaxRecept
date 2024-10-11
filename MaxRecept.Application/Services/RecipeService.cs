using Mapster;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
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

	public void LikeRecipe(int recipeId)
	{
        //var dto = await _recipeRepository.UnitAutocomplete(term);
        //return dto;
        return;
	}
}
