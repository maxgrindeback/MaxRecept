using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<PublicUserInfoDto?> GetPublicUserInfo(string userId)
    {
        var res = await _userRepository.GetPublicUserInfo(userId);
        return res;
    }
}