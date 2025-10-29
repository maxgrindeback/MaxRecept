using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface ICommentRepository
{
    Task<IEnumerable<CommentDto>> GetCommentsAsync(int recipeId);
    Task AddCommentToRecipe(CommentDto comment, int recipeId);
}