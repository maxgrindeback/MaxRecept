using Mapster;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class IngredientRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IIngredientRepository
{
    public async Task<IEnumerable<Domain.DTOs.IngredientDto>> GetIngredientsPagedAsync(int skip, int take)
    {
        await using var context = contextFactory.CreateDbContext();

        var entities = await context.Ingredients
            .Include(i => i.IngredientCategory)
            .OrderBy(i => i.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return entities.Adapt<IEnumerable<Domain.DTOs.IngredientDto>>();
    }

    public async Task<int> GetTotalIngredientCountAsync()
    {
        await using var context = contextFactory.CreateDbContext();
        return await context.Ingredients.CountAsync();
    }
}