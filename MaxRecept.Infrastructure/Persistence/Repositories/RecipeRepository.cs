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
        var entity = await _context.Recipes.FirstOrDefaultAsync(t => t.Id == id);
        return entity == null ? null : _mapper.Map<Recipe>(entity);
    }
}