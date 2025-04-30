using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeTagRepository
{
	Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
    Task<IEnumerable<RecipeTagDto>> GetAllRecipeTagsAsync();
    Task AddRecipeTagAsync(RecipeTagDto dto);
    Task UpdateRecipeTagAsync(RecipeTagDto dto);
}