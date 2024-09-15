using MaxRecept.Domain.Models;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<Recipe?> GetRecipeById(int id);
}