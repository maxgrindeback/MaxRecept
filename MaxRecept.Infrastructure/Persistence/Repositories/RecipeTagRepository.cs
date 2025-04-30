using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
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
    public async Task<IEnumerable<RecipeTagDto>> GetAllRecipeTagsAsync()
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.RecipeTags
            .OrderBy(i => i.TagName)
            .ToListAsync();

        return entities.Adapt<IEnumerable<RecipeTagDto>>();
    }

    public async Task AddRecipeTagAsync(RecipeTagDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = dto.Adapt<RecipeTag>();
        context.RecipeTags.Add(entity);

        await context.SaveChangesAsync();
    }

    public async Task UpdateRecipeTagAsync(RecipeTagDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.RecipeTags.FindAsync(dto.Id) ?? throw new Exception($"RecipeTag {dto.Id} not found.");
        dto.Adapt(entity);

        await context.SaveChangesAsync();
    }
}