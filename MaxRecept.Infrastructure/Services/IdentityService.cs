using MaxRecept.Application.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Services;
public class IdentityService : IIdentityService
{
    private readonly AuthenticationStateProvider _authenticationStateProvider;

    public IdentityService(AuthenticationStateProvider authenticationStateProvider)
    {
        _authenticationStateProvider = authenticationStateProvider;
    }

    public async Task<bool> IsSignedInAsync()
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        return authState.User.Identity != null && authState.User.Identity.IsAuthenticated;
    }

    public async Task<string?> GetUserNameAsync()
    {
        var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
        return authState.User.Identity?.Name;
    }

	public async Task<string?> GetUserIdAsync()
	{
		var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
		var user = authState.User;
		return user.FindFirstValue(ClaimTypes.NameIdentifier);
	}
}
