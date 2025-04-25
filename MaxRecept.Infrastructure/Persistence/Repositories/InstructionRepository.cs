using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class InstructionRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<InstructionRepository> logger) : IInstructionRepository
{

}