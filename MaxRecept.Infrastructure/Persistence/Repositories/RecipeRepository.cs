using Mapster;
using MapsterMapper;
using MaxRecept.Domain.Models;
using MaxRecept.Domain.Repositories;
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

    public async Task<Recipe?> GetRecipeById(int id)
    {
        //var entity = await _context.Recipes.Where(t => t.Id == id)
        //    .Include(r => r.Ingredients)
        //        .ThenInclude(ri => ri.Unit)
        //    .Include(r => r.Instruction)
        //        .ThenInclude(i => i.Steps.OrderBy(s => s.StepNumber))
        //            .ThenInclude(s => s.StepRecipeIngredients)
        //    .Include(r => r.Images)
        //    .FirstOrDefaultAsync();

        //var test = entity == null ? null : _mapper.Map<Recipe>(entity);
        //return test;
        return null;
    }
}