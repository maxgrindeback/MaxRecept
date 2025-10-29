using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mapster;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class CommentRepository(IDbContextFactory<ApplicationDbContext> contextFactory, ILogger<CommentRepository> logger) : ICommentRepository
{
    public async Task<IEnumerable<CommentDto>> GetCommentsAsync(int recipeId)
    {
        await using var context = contextFactory.CreateDbContext();
        
        var commentEntities = await context.Comments
            .Include(t => t.User)
            .Where(t => t.RecipeId == recipeId)
            .ToListAsync();

        return commentEntities.Adapt<IEnumerable<CommentDto>>();
    }

    public async Task AddCommentToRecipe(CommentDto comment, int recipeId)
    {
        using var context = contextFactory.CreateDbContext();

        var newComment = comment.Adapt<Comment>();
        newComment.RecipeId = recipeId;
        await context.Comments.AddAsync(newComment);

        await context.SaveChangesAsync();
    }
}