namespace MaxRecept.Application.Services;

public interface IUserRecipeRelationService
{
	void LikeRecipe(int recipeId, string userId);
	void RemoveLikeFromRecipe(int recipeId, string userId);
	Task<bool> HasLikedRecipe(int recipeId, string userId);
}