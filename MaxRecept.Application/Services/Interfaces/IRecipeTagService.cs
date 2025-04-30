using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IRecipeTagService
{
	Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocomplete(string term);
	Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
    Task<IEnumerable<RecipeTagDto>> GetAllRecipeTagsAsync();
    Task AddRecipeTagAsync(RecipeTagDto dto);
    Task UpdateRecipeTagAsync(RecipeTagDto dto);
}