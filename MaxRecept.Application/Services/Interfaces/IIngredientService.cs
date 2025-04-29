using MaxRecept.Application.Common;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IIngredientService
{
	Task<PaginatedList<IngredientDto>> GetIngredientsPagedAsync(int page, int pageSize); // TODO ta bort?
	Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
	Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync();
	Task AddIngredientAsync(IngredientDto dto);
	Task UpdateIngredientAsync(IngredientDto dto);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
}