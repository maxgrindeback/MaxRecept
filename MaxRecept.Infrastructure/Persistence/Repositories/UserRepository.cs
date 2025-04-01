using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class UserRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IUserRepository
{
    public async Task<PublicUserInfo?> GetPublicUserInfo(string userId)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Users
			.FirstOrDefaultAsync(t => t.Id == userId);

		var test = new PublicUserInfo { UserName = entity.UserName, UserRecipes  = [] };

        return null;
	}
}