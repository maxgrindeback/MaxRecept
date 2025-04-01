using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services;

public interface IUserService
{
    Task<PublicUserInfo?> GetPublicUserInfo(string userId);
}