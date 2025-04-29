using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class IngredientRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IIngredientRepository
{
    public async Task<IEnumerable<IngredientDto>> GetIngredientsPagedAsync(int skip, int take)
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.Ingredients
            .Include(i => i.IngredientCategory)
            .OrderBy(i => i.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return entities.Adapt<IEnumerable<IngredientDto>>();
    }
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
            .Include(set => set.RecipeIngredients)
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

    public async Task AddIngredientAsync(IngredientDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = dto.Adapt<Ingredient>();
        context.Ingredients.Add(entity);

        await context.SaveChangesAsync();
    }
    
    public async Task UpdateIngredientAsync(IngredientDto dto)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Ingredients.FindAsync(dto.Id) ?? throw new Exception($"Ingredient {dto.Id} not found.");
        dto.Adapt(entity);

        await context.SaveChangesAsync();
    }
}