using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<RecipeDto?> GetRecipeByIdAsync(int id, string? userId);
    Task<EditRecipeDto?> GetEditRecipeByIdAsync(int id);
    Task SaveRecipeAsync(EditRecipeDto model);
    Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocompleteAsync(string term);
	Task<IEnumerable<RecipeSearchResultDto>> FilterRecipesAsync(RecipeFilterParamsDto recipeFilterParams, string? userId);
}