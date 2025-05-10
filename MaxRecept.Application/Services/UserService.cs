using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class UserService(IUserRepository userRepository, IIdentityService identityService) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IIdentityService _identityService = identityService;

    public async Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId)
    {
        return await _userRepository.GetCreatedByUserAsync(recipeId);
    }

    public async Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId)
    {
        return await _userRepository.GetPublicUserInfoAsync(userId);
    }
    public async Task<EditApplicationUserDto?> GetEditUserAsync()
    {
        var userId = await _identityService.GetUserIdAsync();
        if(userId == null)
            return null;

        return await _userRepository.GetEditUserAsync(userId);
    }
    public async Task<ApplicationUserDto?> GetCurrentUserAsync()
    {
        var userId = await _identityService.GetUserIdAsync();
        if (userId == null)
            return null;

        return await _userRepository.GetUserAsync(userId);
    }
}