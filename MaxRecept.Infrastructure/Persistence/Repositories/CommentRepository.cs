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

        var commentEntities = context.Comments.Where(t => t.RecipeId == recipeId);
        var comments = BuildCommentTree(commentEntities.ToList());
        // TODO: Borde vara servicen som bygger comment tree?
        return comments.Adapt<IEnumerable<CommentDto>>();
    }

    private List<CommentDto> BuildCommentTree(List<Comment> flatComments)
    {
        // Step 1: Manually map each entity to the domain model (no Replies filled yet)
        var domainLookup = flatComments.ToDictionary(
            c => c.Id,
            c => new Domain.DTOs.CommentDto
            {
                Id = c.Id,
                ParentId = c.ParentId,
                UserId = c.UserId,
                CreatedAtUtc = c.CreatedAtUtc,
                IsDeleted = c.IsDeleted,
                Text = c.Text,
                DisplayName = c.DisplayName,
                Replies = new List<CommentDto>()
            });

        var topLevelComments = new List<CommentDto>();

        // Step 2: Assign children to parents
        foreach (var domainComment in domainLookup.Values)
        {
            if (domainComment.ParentId.HasValue && domainLookup.TryGetValue(domainComment.ParentId.Value, out var parent))
            {
                parent.Replies.Add(domainComment);
            }
            else
            {
                topLevelComments.Add(domainComment);
            }
        }

        return topLevelComments;
    }

    public void AddCommentToRecipe(CommentDto comment, int recipeId)
    {
        using var context = contextFactory.CreateDbContext();

        var newComment = comment.Adapt<Comment>();
        newComment.RecipeId = recipeId;
        context.Comments.Add(newComment);

        context.SaveChanges();
    }
}