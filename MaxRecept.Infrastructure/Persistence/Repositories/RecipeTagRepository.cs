using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.Data.SqlClient;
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

    public async Task<int> AddRecipeTagAsync(RecipeTagDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = dto.Adapt<RecipeTag>();
        context.RecipeTags.Add(entity);

        await context.SaveChangesAsync();
        return entity.Id;
    }

    /// <summary>
    /// Deletes a RecipeTag
    /// </summary>
    /// <param name="id">The tags unique id</param>
    /// <returns>True if row was deleted</returns>
    public async Task<bool> DeleteRecipeTagAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        try
        {
            return (await context.RecipeTags
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync()) > 0;
        }
        catch (SqlException)
        {
            return false; // RecipeTag is probably being used so we can't delete it
        }
    }

    public async Task UpdateRecipeTagAsync(RecipeTagDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.RecipeTags.FindAsync(dto.Id) ?? throw new Exception($"RecipeTag {dto.Id} not found.");
        dto.Adapt(entity);

        await context.SaveChangesAsync();
    }
}