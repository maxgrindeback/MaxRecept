using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MaxRecept.WebUI.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth").WithTags("Auth");

        // Log in
        group.MapPost("/login", async (
            ILoggerFactory lf,
            SignInManager<ApplicationUser> sm,
            UserManager<ApplicationUser> um,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] bool rememberMe) =>
        {
            var log = lf.CreateLogger("Auth");

            //var user = await um.FindByEmailAsync(email); // TODO borde logga in med email istället
            var user = await um.FindByNameAsync(email);
            if (user is null)
            {
                log.LogInformation("Login failed: user not found for '{EmailOrUser}'", email);
                return Results.Unauthorized();
            }

            var result = await sm.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false); // Chatgpt: Flip lockoutOnFailure to true and configure lockout in Identity options

            if (result.Succeeded) return Results.Ok();
            if (result.IsLockedOut) return Results.StatusCode(423);
            //if (!await um.IsEmailConfirmedAsync(user)) return Results.StatusCode(403); // Todo testa och använd?

            log.LogInformation("Login failed: bad credentials for '{UserName}'", user.UserName);
            return Results.Unauthorized();
        }).DisableAntiforgery();


        // Log out
        group.MapPost("/logout", async (HttpContext ctx) =>
        {
            await ctx.SignOutAsync(IdentityConstants.ApplicationScheme);
            return Results.Ok();
        }).DisableAntiforgery();

        return endpoints;
    }
}