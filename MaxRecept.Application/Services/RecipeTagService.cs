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
        return await _recipeTagRepository.GetRecipeTagAutocompleteOptionsFromRecipeTagIds(recipeTagIds);
    }
}