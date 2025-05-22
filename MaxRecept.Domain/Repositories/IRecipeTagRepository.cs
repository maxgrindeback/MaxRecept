using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeTagRepository
{
	Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
    Task<IEnumerable<RecipeTagDto>> GetAllRecipeTagsAsync();
    Task<int> AddRecipeTagAsync(RecipeTagDto dto);
    Task<bool> DeleteRecipeTagAsync(int id);
    Task UpdateRecipeTagAsync(RecipeTagDto dto);
}