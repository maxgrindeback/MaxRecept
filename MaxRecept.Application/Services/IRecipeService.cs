using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Application.Services;

public interface IRecipeService
{
    Task<RecipeViewModel> GetRecipeByIdAsync(int id);
    Task<UnitViewModel> GetUnitByIdAsync(int id);
    Task<IngredientViewModel> GetIngredientByIdAsync(int id);
	Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term);
	void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipe(int recipeId, string userId);
	Task<IEnumerable<RecipeViewModel>> FilterRecipes(RecipeFilterParams recipeFilterParams);
	Task<IEnumerable<UnitViewModel>> GetUnitsWithUnitType(UnitType unitType);
}