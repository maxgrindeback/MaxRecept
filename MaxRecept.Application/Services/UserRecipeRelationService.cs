using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class UserRecipeRelationService(IRecipeRepository recipeRepository, IUserRecipeRelationRepository userRecipeRelationRepository) : IUserRecipeRelationService
{
	private readonly IRecipeRepository _recipeRepository = recipeRepository;
	private readonly IUserRecipeRelationRepository _userRecipeRelationRepository = userRecipeRelationRepository;

	public void LikeRecipe(int recipeId, string userId)
	{
		_userRecipeRelationRepository.LikeRecipe(recipeId, userId);
		return;
	}
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		_userRecipeRelationRepository.RemoveLikeFromRecipe(recipeId, userId);
		return;
	}
	public async Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		return await _userRecipeRelationRepository.HasLikedRecipe(recipeId, userId);
	}
}