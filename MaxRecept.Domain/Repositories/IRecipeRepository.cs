using MaxRecept.Domain.Entities;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<Recipe> GetRecipeById(int id);
}