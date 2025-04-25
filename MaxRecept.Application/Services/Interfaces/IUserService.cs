using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services.Interfaces;

public interface IUserService
{
    Task<PublicUserInfoDto?> GetPublicUserInfo(string userId);
}