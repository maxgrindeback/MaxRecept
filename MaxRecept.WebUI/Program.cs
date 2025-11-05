using Blazored.LocalStorage;
using BlazorPro.BlazorSize;
using Mapster;
using MaxRecept.Application;
using MaxRecept.Application.Mappers;
using MaxRecept.Infrastructure;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.WebUI;
using MaxRecept.WebUI.Components;
using MaxRecept.WebUI.Components.Pages.Account;
using MaxRecept.WebUI.Mappers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MudBlazor;
using MudBlazor.Services;
using MudExtensions.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped(sp =>
{
    var nav = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWebUI();
builder.Services.AddMapster();
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddResizeListener();
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.HideTransitionDuration = 300;
    config.SnackbarConfiguration.ShowTransitionDuration = 300;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});
builder.Services.AddMudExtensions();

// https://github.com/dotnet/aspnetcore/issues/38842 (file input)
builder.Services
       .AddServerSideBlazor()
       .AddHubOptions(opt =>
       {
           opt.DisableImplicitFromServicesParameters = true;
       });

builder.Services.AddAuthorization();


var app = builder.Build();

RecipeMapper.ConfigureMappings();
ViewModelMapper.ConfigureMappings();

// Handle circular references
TypeAdapterConfig.GlobalSettings.Default.PreserveReference(true); // behövs detta?

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

// No cache in development
if (app.Environment.IsDevelopment())
{
    app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            ctx.Context.Response.Headers.Append("Cache-Control", "no-cache, no-store");
            ctx.Context.Response.Headers.Append("Expires", "-1");
        }
    });
}
else
{
    app.UseStaticFiles();
}

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
//app.MapAdditionalIdentityEndpoints();

// LOGIN
//app.MapPost("/auth/login", async (
//    SignInManager<ApplicationUser> sm,
//    HttpContext ctx,
//    [FromForm] string email,
//    [FromForm] string password,
//    [FromForm] bool rememberMe) =>
//{
//    var result = await sm.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);
//    if (result.Succeeded) return Results.Ok();
//    if (result.RequiresTwoFactor) return Results.StatusCode(409);
//    if (result.IsLockedOut) return Results.StatusCode(423);
//    return Results.BadRequest();
//})
//.DisableAntiforgery(); // keep it simple for now

// Program.cs
//app.MapPost("/auth/login", async (
//    SignInManager<ApplicationUser> sm,
//    UserManager<ApplicationUser> um,
//    [FromForm] string email,          // label says email, but it might be username
//    [FromForm] string password,
//    [FromForm] bool rememberMe) =>
//{
//    var user =
//        await um.FindByNameAsync(email) ??
//        await um.FindByEmailAsync(email);

//    if (user is null)
//        return Results.BadRequest(new { error = "UserNotFound" });

//    var result = await sm.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);

//    if (result.Succeeded) return Results.Ok();
//    if (result.RequiresTwoFactor) return Results.StatusCode(409);
//    if (result.IsLockedOut) return Results.StatusCode(423);

//    return Results.BadRequest(new { error = "InvalidCredentials" });
//}).DisableAntiforgery();

app.MapPost("/auth/login", async (
    ILoggerFactory lf,
    SignInManager<ApplicationUser> sm,
    UserManager<ApplicationUser> um,
    [FromForm] string email,          // can be username or email, that's fine
    [FromForm] string password,
    [FromForm] bool rememberMe) =>
{
    var log = lf.CreateLogger("Auth");

    var user = await um.FindByNameAsync(email) ?? await um.FindByEmailAsync(email);
    if (user is null)
    {
        log.LogInformation("Login failed: user not found for '{EmailOrUser}'", email);
        return Results.Unauthorized(); // 401
    }

    var result = await sm.PasswordSignInAsync(user, password, rememberMe, lockoutOnFailure: false);

    if (result.Succeeded) return Results.Ok();
    if (result.RequiresTwoFactor) return Results.StatusCode(409);   // 2FA
    if (result.IsLockedOut) return Results.StatusCode(423);   // Locked

    log.LogInformation("Login failed: bad credentials for '{UserName}'", user.UserName);
    return Results.Unauthorized(); // 401
}).DisableAntiforgery();



// LOGOUT
app.MapPost("/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(IdentityConstants.ApplicationScheme);
    return Results.Ok();
})
.DisableAntiforgery();

// OPTIONAL: clear external cookie
app.MapPost("/auth/clear-external", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(IdentityConstants.ExternalScheme);
    return Results.Ok();
})
.DisableAntiforgery();

app.MapGet("/whoami", (HttpContext ctx) =>
{
    var u = ctx.User;
    return Results.Ok(new
    {
        Authenticated = u.Identity?.IsAuthenticated ?? false,
        Name = u.Identity?.Name,
        Claims = u.Claims.Select(c => new { c.Type, c.Value })
    });
});

app.MapStaticAssets();
app.Run();