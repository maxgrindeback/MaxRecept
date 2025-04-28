using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class CommentService(ICommentRepository commentRepository) : ICommentService
{
    private readonly ICommentRepository _commentRepository = commentRepository;

    public async Task<IEnumerable<CommentDto>> GetCommentsAsync(int recipeId)
    {
        var flatComments = await _commentRepository.GetCommentsAsync(recipeId);
        var commentTree = BuildCommentTree(flatComments.ToList());
        return commentTree;
    }
    private List<CommentDto> BuildCommentTree(List<CommentDto> flatComments)
    {
        // TODO flytta metod någon annanstans?
        var domainLookup = flatComments.ToDictionary(
            c => c.Id,
            c => new CommentDto
            {
                Id = c.Id,
                ParentId = c.ParentId,
                UserId = c.UserId,
                CreatedAtUtc = c.CreatedAtUtc,
                IsDeleted = c.IsDeleted,
                Text = c.Text,
                DisplayName = c.DisplayName,
                IpAddress = c.IpAddress,
                Replies = new List<CommentDto>()
            });

        var topLevelComments = new List<CommentDto>();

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
        _commentRepository.AddCommentToRecipe(comment, recipeId);
    }
}