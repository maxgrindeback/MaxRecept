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
        return await _commentRepository.GetCommentsAsync(recipeId);
    }

    public void AddCommentToRecipe(CommentDto comment, int recipeId)
    {
        _commentRepository.AddCommentToRecipe(comment, recipeId);
    }
}