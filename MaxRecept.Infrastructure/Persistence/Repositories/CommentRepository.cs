using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class CommentRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<CommentRepository> logger) : ICommentRepository
{

}