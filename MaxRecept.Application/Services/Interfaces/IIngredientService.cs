using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IIngredientService
{
	Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
	Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync();
	Task<int> AddIngredientAsync(IngredientDto dto);
    Task<bool> DeleteIngredientAsync(int id);
    Task UpdateIngredientAsync(IngredientDto dto);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
}