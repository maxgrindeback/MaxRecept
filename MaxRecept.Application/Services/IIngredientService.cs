using MaxRecept.Application.Common;
using MaxRecept.Domain.Models;

namespace MaxRecept.Application.Services;

public interface IIngredientService
{
	Task<PaginatedList<Ingredient>> GetIngredientsPagedAsync(int page, int pageSize);
}