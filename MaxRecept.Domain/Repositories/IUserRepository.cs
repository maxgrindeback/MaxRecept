using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IUserRepository
{
    Task<PublicUserInfo?> GetPublicUserInfo(string userId);
}