using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class InstructionRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<InstructionRepository> logger) : IInstructionRepository
{
    public async Task<IEnumerable<InstructionDto>> GetInstructionsByRecipeIdAsync(int recipeId)
    {
        await using var context = contextFactory.CreateDbContext();

        var instructions = await context.Instructions
            .Where(instr => instr.RecipeId == recipeId)
            .Include(instr => instr.Steps.OrderBy(step => step.StepNumber))
                .ThenInclude(step => step.StepRecipeIngredients)
            .ToListAsync();

        return instructions.Adapt<List<InstructionDto>>();
    }
}