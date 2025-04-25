using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IUserRepository
{
    Task<PublicUserInfoDto?> GetPublicUserInfo(string userId);
}