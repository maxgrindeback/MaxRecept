using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<ViewRecipeDto?> GetRecipeByIdAsync(int id);
    Task<EditRecipeDto?> GetEditRecipeByIdAsync(int id);
    Task UpdateRecipeAsync(EditRecipeDto model);
    Task AddRecipeAsync(EditRecipeDto model);
    Task<UnitDto?> GetUnitByIdAsync(int id);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
	Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocompleteAsync(string term);
	Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> UnitAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
    Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
    void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipeAsync(int recipeId, string userId);
	Task<IEnumerable<RecipeSearchResultDto>> FilterRecipesAsync(RecipeFilterParamsDto recipeFilterParams);
	Task<IEnumerable<UnitDto>> GetUnitsWithUnitTypeAsync(UnitType unitType);
	void AddNoteToRecipe(int recipeId, string note, string? userId = null);
	void AddCommentToRecipe(CommentDto comment, int recipeId);
}