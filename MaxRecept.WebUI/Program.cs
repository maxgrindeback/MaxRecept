using Blazored.LocalStorage;
using BlazorPro.BlazorSize;
using Mapster;
using MaxRecept.Application;
using MaxRecept.Application.Mappers;
using MaxRecept.Infrastructure;
using MaxRecept.WebUI;
using MaxRecept.WebUI.Components;
using MaxRecept.WebUI.Endpoints;
using MaxRecept.WebUI.Mappers;
using Microsoft.AspNetCore.Components;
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

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.ReturnUrlParameter = "ReturnUrl";
    // TODO kolla om nåt mer ska fixas här, typ AccessDeniedPath
});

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

app.MapAuthEndpoints();

app.MapStaticAssets();
app.Run();