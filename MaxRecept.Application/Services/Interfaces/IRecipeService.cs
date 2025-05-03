using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IRecipeService
{
    Task<RecipeDto> GetRecipeByIdAsync(int id);
    Task<EditRecipeDto> GetEditRecipeByIdAsync(int id);
    Task UpdateRecipeAsync(EditRecipeDto dto);
    Task AddRecipeAsync(EditRecipeDto dto);
    Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term);
	Task<IEnumerable<RecipeSearchResultDto>> FilterRecipes(RecipeFilterParamsDto recipeFilterParams);
}