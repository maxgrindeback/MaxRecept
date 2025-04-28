namespace MaxRecept.Domain.Repositories;

public interface ILikeRepository
{
    void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipeAsync(int recipeId, string userId);
}