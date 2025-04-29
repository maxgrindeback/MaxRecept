using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class IngredientService(IIngredientRepository ingredientRepository) : IIngredientService
{
    private readonly IIngredientRepository _ingredientRepository = ingredientRepository;
    
    public async Task<PaginatedList<IngredientDto>> GetIngredientsPagedAsync(int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;
        var ingredients = (await _ingredientRepository.GetIngredientsPagedAsync(skip, pageSize)).ToList();
        var total = await _ingredientRepository.GetTotalIngredientCountAsync();

        return new PaginatedList<IngredientDto>(ingredients, total, page, pageSize);
    }
    
    public async Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync()
    {
        return await _ingredientRepository.GetAllIngredientsAsync();
    }

    public async Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync()
    {
        return await _ingredientRepository.GetAllIngredientCategoriesAsync(); 
    }

    public async Task AddIngredientAsync(IngredientDto dto)
    {
        await _ingredientRepository.AddIngredientAsync(dto);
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
        return await _ingredientRepository.GetIngredientAutocompleteOptionsFromIngredientIds(ingredientIds);
    }
}