using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RecipeTagService(IRecipeTagRepository recipeTagRepository) : IRecipeTagService
{
    private readonly IRecipeTagRepository _recipeTagRepository = recipeTagRepository;

    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocomplete(string term)
    {
        return await _recipeTagRepository.RecipeTagAutocompleteAsync(term);
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds)
    {
        // Not in use at the moment since we're loading all the data into the search page, might be in use later if we add the search feature back
        return await _recipeTagRepository.GetRecipeTagAutocompleteOptionsFromRecipeTagIds(recipeTagIds);
    }
    public async Task<IEnumerable<RecipeTagDto>> GetAllRecipeTagsAsync()
    {
        return await _recipeTagRepository.GetAllRecipeTagsAsync();
    }

    public async Task<int> AddRecipeTagAsync(RecipeTagDto dto)
    {
        return await _recipeTagRepository.AddRecipeTagAsync(dto);
    }

    public async Task<bool> DeleteRecipeTagAsync(int id)
    {
        return await _recipeTagRepository.DeleteRecipeTagAsync(id);
    }

    public async Task UpdateRecipeTagAsync(RecipeTagDto dto)
    {
        await _recipeTagRepository.UpdateRecipeTagAsync(dto);
    }
}