using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class LikeService(ILikeRepository likeRepository, IIdentityService identityService) : ILikeService
{
    private readonly ILikeRepository _likeRepository = likeRepository;
    private readonly IIdentityService _identityService = identityService;

    public async Task LikeRecipeAsync(int recipeId)
	{
		var userId = await _identityService.GetUserIdAsync();

		if(userId != null)
			_likeRepository.LikeRecipe(recipeId, userId);
	}
	public async Task RemoveLikeFromRecipeAsync(int recipeId)
	{
        var userId = await _identityService.GetUserIdAsync();

        if (userId != null)
            _likeRepository.RemoveLikeFromRecipe(recipeId, userId);
	}
	public async Task<bool> HasLikedRecipeAsync(int recipeId)
	{
        var userId = await _identityService.GetUserIdAsync();
        if (userId != null)
		{
            return await _likeRepository.HasLikedRecipeAsync(recipeId, userId);
		}
		else
		{
			return false;
		}
	}
}