using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class IngredientService(IIngredientRepository ingredientRepository) : IIngredientService
{
    private readonly IIngredientRepository _ingredientRepository = ingredientRepository;
    
    public async Task<PaginatedList<Ingredient>> GetIngredientsPagedAsync(int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;
        var ingredients = (await _ingredientRepository.GetIngredientsPagedAsync(skip, pageSize)).ToList();
        var total = await _ingredientRepository.GetTotalIngredientCountAsync();

        return new PaginatedList<Ingredient>(ingredients, total, page, pageSize);
    }
}