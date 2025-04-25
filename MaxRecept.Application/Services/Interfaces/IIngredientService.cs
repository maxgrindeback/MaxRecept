using MaxRecept.Application.Common;
using MaxRecept.Domain.Models;

namespace MaxRecept.Application.Services.Interfaces;

public interface IIngredientService
{
	Task<PaginatedList<Ingredient>> GetIngredientsPagedAsync(int page, int pageSize);
}