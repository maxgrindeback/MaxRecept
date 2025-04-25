using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetCommentsAsync(int recipeId);
    void AddCommentToRecipe(CommentDto comment, int recipeId);
}