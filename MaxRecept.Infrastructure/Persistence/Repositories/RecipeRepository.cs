using MaxRecept.Domain.Entities;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly AppDbContext _context;

    public RecipeRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Recipe> GetRecipeById(int id)
    {
        throw new NotImplementedException();
    }
}