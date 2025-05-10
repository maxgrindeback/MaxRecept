using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IUserService
{
    Task<PublicUserInfoDto?> GetPublicUserInfoAsync(string userId);
    Task<ApplicationUserDto?> GetCreatedByUserAsync(int recipeId);
    Task<ApplicationUserDto?> GetCurrentUserAsync();
    Task<EditApplicationUserDto?> GetEditUserAsync();
}