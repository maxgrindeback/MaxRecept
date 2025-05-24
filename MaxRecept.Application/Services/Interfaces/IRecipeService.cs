using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IRecipeService
{
    Task<RecipeDto> GetRecipeByIdAsync(int id);
    Task<RecipeDto> GetEditRecipeByIdAsync(int id);
    Task UpdateRecipeAsync(RecipeDto dto);
    Task AddRecipeAsync(RecipeDto dto);
    Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term);
	Task<IEnumerable<RecipeSearchResultDto>> FilterRecipes(RecipeFilterParamsDto recipeFilterParams);
}