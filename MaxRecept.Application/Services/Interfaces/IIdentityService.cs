using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services;

public interface IIdentityService
{
    Task<bool> IsSignedInAsync();
    Task<string?> GetUserNameAsync();
    Task<string?> GetUserIdAsync();
}