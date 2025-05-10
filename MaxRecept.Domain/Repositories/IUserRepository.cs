using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IUserRepository
{
    Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId);
    Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId);
    Task<EditApplicationUserDto?> GetEditUserAsync(string userId);
}