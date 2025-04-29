using MaxRecept.Application.Common;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IIngredientService
{
	Task<PaginatedList<IngredientDto>> GetIngredientsPagedAsync(int page, int pageSize);
	Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
	Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync();
	Task AddIngredientAsync(IngredientDto dto);
	Task UpdateIngredientAsync(IngredientDto dto);
}