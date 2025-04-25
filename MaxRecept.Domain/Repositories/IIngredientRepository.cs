using MaxRecept.Domain.Models;

namespace MaxRecept.Domain.Repositories;

public interface IIngredientRepository
{
    Task<IEnumerable<Ingredient>> GetIngredientsPagedAsync(int skip, int take);
    Task<int> GetTotalIngredientCountAsync();
}