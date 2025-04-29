using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeTagRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : IRecipeTagRepository
{
    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.RecipeTags
			.Where(t => t.TagName != null)
			.Where(t => t.TagName!.ToLower().Contains(term))
			.Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.TagName!, null))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds)
    {
        await using var context = contextFactory.CreateDbContext();

        var options = await context.RecipeTags
            .Where(t => recipeTagIds.Contains(t.Id))
            .Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.TagName ?? "", null))
            .ToListAsync();

        return options;
    }
}