namespace MaxRecept.Application.Services.Interfaces;

public interface ILikeService
{
    Task LikeRecipeAsync(int recipeId);
    Task RemoveLikeFromRecipeAsync(int recipeId);
    Task<bool> HasLikedRecipeAsync(int recipeId);
}