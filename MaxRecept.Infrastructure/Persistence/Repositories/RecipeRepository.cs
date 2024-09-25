using Mapster;
using MaxRecept.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly AppDbContext _context;

    public RecipeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Models.Recipe?> GetRecipeById(int id)
    {
        var entity = await _context.Recipes.Where(t => t.Id == id)
            .Include(t => t.Ingredients)
                .ThenInclude(t => t.Unit)
            .Include(t => t.Ingredients)
                .ThenInclude((Entities.IngredientAsIngredient t) => ((Entities.IngredientAsIngredient)t).Ingredient) // få det att funka sen  kolla att det mappas ner till viewmodel
            .Include(t => t.Ingredients)
                .ThenInclude(t => (t as Entities.RecipeAsIngredient).UsedRecipe)
            .Include(t => t.Instruction)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images)
            .FirstOrDefaultAsync();
        var test = entity == null ? null : entity.Adapt<Domain.Models.Recipe>();
        return test;
    }
}