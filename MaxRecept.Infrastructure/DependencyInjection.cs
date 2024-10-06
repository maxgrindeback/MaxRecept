using MaxRecept.Application.Services;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence;
using MaxRecept.Infrastructure.Persistence.Repositories;
using MaxRecept.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MaxRecept.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
		services.AddDatabase(configuration);
		services.AddServices();
		services.AddAuthenticationService(configuration);

		return services;
    }

	private static IServiceCollection AddDatabase(this IServiceCollection services,
	IConfiguration configuration)
	{
		services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
		return services;
	}

	private static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddTransient<IRecipeRepository, RecipeRepository>();
		services.AddTransient<IRecipeService, RecipeService>();
		return services;
	}

		private static IServiceCollection AddAuthenticationService(this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddIdentityCore<ApplicationUser>()
			.AddRoles<ApplicationRole>()
			.AddEntityFrameworkStores<AppDbContext>()
			.AddSignInManager()
			.AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>()
			.AddDefaultTokenProviders();

		services.Configure<IdentityOptions>(options =>
		{
			var identitySettings = configuration.GetRequiredSection(IDENTITY_SETTINGS_KEY).Get<IdentitySettings>();
			identitySettings = identitySettings ?? new IdentitySettings();
			// Password settings
			options.Password.RequireDigit = identitySettings.RequireDigit;
			options.Password.RequiredLength = identitySettings.RequiredLength;
			options.Password.RequireNonAlphanumeric = identitySettings.RequireNonAlphanumeric;
			options.Password.RequireUppercase = identitySettings.RequireUpperCase;
			options.Password.RequireLowercase = identitySettings.RequireLowerCase;

			// Lockout settings
			options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(DEFAULT_LOCKOUT_TIME_SPAN_MINUTES);
			options.Lockout.MaxFailedAccessAttempts = MAX_FAILED_ACCESS_ATTEMPTS;
			options.Lockout.AllowedForNewUsers = true;

			// Default SignIn settings.
			options.SignIn.RequireConfirmedEmail = true;
			options.SignIn.RequireConfirmedPhoneNumber = false;
			options.SignIn.RequireConfirmedAccount = true;

			// User settings
			options.User.RequireUniqueEmail = true;
			//options.Tokens.EmailConfirmationTokenProvider = "Email";

		});

		services.AddScoped<IIdentityService, IdentityService>()
			.AddAuthorizationCore(options =>
			{
				options.AddPolicy("CanPurge", policy => policy.RequireUserName(UserName.Administrator));
				// Here I stored necessary permissions/roles in a constant
				foreach (var prop in typeof(Permissions).GetNestedTypes().SelectMany(c =>
							 c.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)))
				{
					var propertyValue = prop.GetValue(null);
					if (propertyValue is not null)
						options.AddPolicy((string)propertyValue,
							policy => policy.RequireClaim(ApplicationClaimTypes.Permission, (string)propertyValue));
				}
			})
			.AddAuthentication(options =>
			{
				options.DefaultScheme = IdentityConstants.ApplicationScheme;
				options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
			})
			//.AddMicrosoftAccount(microsoftOptions =>
			//{
			//	microsoftOptions.ClientId = configuration.GetValue<string>("Authentication:Microsoft:ClientId") ?? string.Empty;
			//	microsoftOptions.ClientSecret = configuration.GetValue<string>("Authentication:Microsoft:ClientSecret") ?? string.Empty;
			//	//microsoftOptions.CallbackPath = new PathString("/pages/authentication/ExternalLogin"); # dotn't set this parameter!!
			//})
			//.AddGoogle(googleOptions =>
			//{
			//	googleOptions.ClientId = configuration.GetValue<string>("Authentication:Google:ClientId") ?? string.Empty;
			//	googleOptions.ClientSecret = configuration.GetValue<string>("Authentication:Google:ClientSecret") ?? string.Empty; ;
			//}
			//)
			//.AddFacebook(facebookOptions =>
			//{
			//    facebookOptions.AppId = configuration.GetValue<string>("Authentication:Facebook:AppId") ?? string.Empty;
			//    facebookOptions.AppSecret = configuration.GetValue<string>("Authentication:Facebook:AppSecret") ?? string.Empty;
			//})
			.AddIdentityCookies(options => { });

		services.ConfigureApplicationCookie(options =>
		{
			options.ExpireTimeSpan = TimeSpan.FromDays(15);
			options.SlidingExpiration = true;
			options.SessionStore = new MemoryCacheTicketStore();
		});
		services.AddDataProtection().PersistKeysToDbContext<ApplicationDbContext>();

		services.AddSingleton<UserService>()
			.AddSingleton<IUserService>(sp =>
			{
				var service = sp.GetRequiredService<UserService>();
				service.Initialize();
				return service;
			});

		return services;
	}
}