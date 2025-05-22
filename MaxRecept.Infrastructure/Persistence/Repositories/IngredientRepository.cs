using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class IngredientRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IIngredientRepository
{
    public async Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync()
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.Ingredients
            .Include(i => i.IngredientCategory)
            .OrderBy(i => i.Name)
            .ToListAsync();

        return entities.Adapt<IEnumerable<IngredientDto>>();
    }
    public async Task<int> GetTotalIngredientCountAsync()
    {
        await using var context = contextFactory.CreateDbContext();
        return await context.Ingredients.CountAsync();
    }

    public async Task<IEnumerable<RecipeIngredientSetDto>> GetRecipeIngredientSetsByRecipeIdAsync(int recipeId)
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.RecipeIngredientSets
            .Where(set => set.RecipeId == recipeId)
            .Include(set => set.RecipeIngredients.OrderBy(t => t.SortOrder))
                .ThenInclude(ri => ri.Unit)
            .ToListAsync();

        // Loading derived entities
        if (entities != null)
        {
            foreach (var ingredientSet in entities)
            {
                context.Entry(ingredientSet)
                    .Collection(t => t.RecipeIngredients)
                    .Query()
                    .OfType<IngredientAsIngredient>()
                    .Include(t => t.Ingredient)
                    .Load();

                context.Entry(ingredientSet)
                    .Collection(t => t.RecipeIngredients)
                    .Query()
                    .OfType<RecipeAsIngredient>()
                    .Include(t => t.UsedRecipe)
                    .Load();
            }
        }

        return entities.Adapt<IEnumerable<RecipeIngredientSetDto>>();
    }

    public async Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync()
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.IngredientCategories.ToListAsync();
        return entities.Adapt<IEnumerable<IngredientCategoryDto>>();
    }

    public async Task<int> AddIngredientAsync(IngredientDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = dto.Adapt<Ingredient>();
        context.Ingredients.Add(entity);

        await context.SaveChangesAsync();
        return entity.Id;
    }

    /// <summary>
    /// Deletes an Ingredient
    /// </summary>
    /// <param name="id">The ingredients unique id</param>
    /// <returns>True if row was deleted</returns>
    public async Task<bool> DeleteIngredientAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        try
        {
            return (await context.Ingredients
                .Where(t => t.Id == id)
                .ExecuteDeleteAsync()) > 0;
        }
        catch (SqlException)
        {
            return false; // Ingredient is probably being used so we can't delete it
        }
    }

    public async Task UpdateIngredientAsync(IngredientDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Ingredients.FindAsync(dto.Id) ?? throw new Exception($"Ingredient {dto.Id} not found.");
        dto.Adapt(entity);

        await context.SaveChangesAsync();
    }
    public async Task<IngredientDto?> GetIngredientByIdAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Ingredients
            .FirstOrDefaultAsync(t => t.Id == id);

        var model = entity?.Adapt<IngredientDto>();
        return model;
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocompleteAsync(string term)
    {
        await using var context = contextFactory.CreateDbContext();
        var options = await context.Ingredients
            .Where(t => t.Name.ToLower().Contains(term.ToLower()))
            .Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.Name, t.IngredientCategory.Name))
            .ToListAsync();

        return options;
    }
    public async Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds)
    {
        await using var context = contextFactory.CreateDbContext();

        var options = await context.Ingredients
            .Where(t => ingredientIds.Contains(t.Id))
            .Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.Name, null))
            .ToListAsync();

        return options;
    }
}