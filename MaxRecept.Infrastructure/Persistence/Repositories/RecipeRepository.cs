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
            //.Include(t => t.Ingredients)
            ////    .ThenInclude(t => t.Unit)
            .Include(t => t.Instruction) // funkar med bara denna, kanske för jag la till jsonignore?
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber)) // men inte om man har denna också
            ////.Include(t => t.Images)
            .FirstOrDefaultAsync();

        //context.People.Include(person => (person as Student).School).ToList()
        var test = entity == null ? null : _mapper.Map<Recipe>(entity);
        //return test;
        return null;
    }
}