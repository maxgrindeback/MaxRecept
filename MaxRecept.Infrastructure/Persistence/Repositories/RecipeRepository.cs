using Mapster;
using MapsterMapper;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public RecipeRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Domain.Models.Recipe?> GetRecipeById(int id)
    {
        var entity = await _context.Recipes.Where(t => t.Id == id)
            .Include(t => t.Ingredients)
                .ThenInclude(t => t.Unit)
            .Include(t => t.Instruction)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images)
            .FirstOrDefaultAsync();
        var test = entity == null ? null : _mapper.Map<Recipe>(entity); // TODO se till att det mappas med mapperly, automapper, eller mapster
        //return test;
        return null;
    }
}