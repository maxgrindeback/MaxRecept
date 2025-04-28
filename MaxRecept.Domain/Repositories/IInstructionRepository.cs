using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IInstructionRepository
{
    Task<IEnumerable<InstructionDto>> GetInstructionsByRecipeIdAsync(int recipeId);
}