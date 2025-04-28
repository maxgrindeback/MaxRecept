using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId)
    {
        var dto = await _userRepository.GetCreatedByUserAsync(recipeId);
        return dto;
    }

    public async Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId)
    {
        var dto = await _userRepository.GetPublicUserInfoAsync(userId);
        return dto;
    }
}