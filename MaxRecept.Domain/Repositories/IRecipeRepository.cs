using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<Recipe?> GetRecipeById(int id);
    Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term);
	void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipe(int recipeId, string userId);
	Task<IEnumerable<Recipe>> FilterRecipes(RecipeFilterParams recipeFilterParams);
	Task<IEnumerable<Unit>> GetUnitsWithUnitType(UnitType unitType);
}