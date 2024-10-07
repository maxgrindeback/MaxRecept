using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly ApplicationDbContext _context;

    public RecipeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Models.Recipe?> GetRecipeById(int id)
    {
        var entity = await _context.Recipes.Where(t => t.Id == id)
            .Include(t => t.RecipeIngredients)
                .ThenInclude(t => t.Unit)
            .Include(t => t.Instruction)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images)
            .AsSplitQuery()
            .FirstOrDefaultAsync();

        // Loading derived entities
        if (entity != null)
        {
            _context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<Entities.IngredientAsIngredient>()
                .Include(t => t.Ingredient)
                .Load();

            _context.Entry(entity)
                .Collection(t => t.RecipeIngredients)
                .Query()
                .OfType<Entities.RecipeAsIngredient>() // TODO usedrecipe är null när man hämtar från db
                .Include(t => t.UsedRecipe)
                .Load();
        }

        var test = entity == null ? null : entity.Adapt<Domain.Models.Recipe>(); ///
        return test;
    }

	public async Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term)
	{
		var options = await _context.Ingredients
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term)
	{
		var options = await _context.Recipes
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term)
	{
		var options = await _context.Units
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name))
			.ToListAsync();

		return options;
	}
}