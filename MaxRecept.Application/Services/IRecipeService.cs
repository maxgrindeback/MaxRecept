using MaxRecept.Application.Common;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;

namespace MaxRecept.Application.Services;

public interface IRecipeService
{
    Task<ViewRecipe> GetRecipeByIdAsync(int id);
    Task<EditRecipe> GetEditRecipeByIdAsync(int id);
    Task UpdateRecipeAsync(EditRecipe model);
    Task AddRecipeAsync(EditRecipe model);
	Task<Unit?> GetUnitByIdAsync(int id);
    Task<Ingredient?> GetIngredientByIdAsync(int id);
	Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term);
	Task<IEnumerable<AutocompleteOption>> RecipeTagAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term);
	Task<IEnumerable<AutocompleteOption>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
	Task<IEnumerable<AutocompleteOption>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
	void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipe(int recipeId, string userId);
	Task<IEnumerable<RecipeSearchResult>> FilterRecipes(RecipeFilterParams recipeFilterParams);
	Task<IEnumerable<Unit>> GetUnitsWithUnitType(UnitType unitType);
    void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null);
    void AddNoteToRecipe(int recipeId, string note, string? userId = null);
    void AddCommentToRecipe(Comment comment, int recipeId);
    Task<RecipeRating> GetRecipeRating(int recipeId);
}