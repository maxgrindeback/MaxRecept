using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class IngredientService(IIngredientRepository ingredientRepository) : IIngredientService
{
    private readonly IIngredientRepository _ingredientRepository = ingredientRepository;

    public async Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync()
    {
        return await _ingredientRepository.GetAllIngredientsAsync();
    }

    public async Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync()
    {
        return await _ingredientRepository.GetAllIngredientCategoriesAsync(); 
    }

    public async Task<int> AddIngredientAsync(IngredientDto dto)
    {
        return await _ingredientRepository.AddIngredientAsync(dto);
    }
    public async Task<bool> DeleteIngredientAsync(int id)
    {
        return await _ingredientRepository.DeleteIngredientAsync(id);
    }

    public async Task UpdateIngredientAsync(IngredientDto dto)
    {
        await _ingredientRepository.UpdateIngredientAsync(dto);
    }

    public async Task<IngredientDto?> GetIngredientByIdAsync(int id)
    {
        return await _ingredientRepository.GetIngredientByIdAsync(id);
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocomplete(string term)
    {
        return await _ingredientRepository.IngredientAutocompleteAsync(term);
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds)
    {
        // Not in use at the moment since we're loading all the data into the search page, might be in use later if we add the search feature back
        return await _ingredientRepository.GetIngredientAutocompleteOptionsFromIngredientIds(ingredientIds);
    }
}