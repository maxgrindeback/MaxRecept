using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IUserRepository
{
    Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId);
    Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId);
    Task<ApplicationUserDto?> GetUserAsync(string userId);
    Task<EditApplicationUserDto?> GetEditUserAsync(string userId);
}