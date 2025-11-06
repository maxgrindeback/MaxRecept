using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.Repositories;
using MaxRecept.Domain.Services;
using MaxRecept.Infrastructure.Components.Account;
using MaxRecept.Infrastructure.Persistence;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.Infrastructure.Persistence.Repositories;
using MaxRecept.Infrastructure.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MaxRecept.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
		services.AddDatabase(configuration);
		services.AddExternalServices(configuration);
        services.AddServices();
		services.AddRepositories();
		services.AddAuthentication();

		return services;
    }

	private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
	{
		//chatgpt sa att man ska ha denna istället?
        //services.AddDbContext<ApplicationDbContext>(options =>
        //{
        //    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        //});
        services.AddDbContextFactory<ApplicationDbContext>(options =>
		{
			options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
		});
		return services;
	}

	private static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddTransient<IIdentityService, IdentityService>();
        return services;
	}

	private static IServiceCollection AddRepositories(this IServiceCollection services)
	{
		services.AddTransient<IRecipeRepository, RecipeRepository>();
		services.AddTransient<IUserRepository, UserRepository>();
		services.AddTransient<IIngredientRepository, IngredientRepository>();
		services.AddTransient<IInstructionRepository, InstructionRepository>();
		services.AddTransient<ICommentRepository, CommentRepository>();
		services.AddTransient<IRatingRepository, RatingRepository>();
		services.AddTransient<INoteRepository, NoteRepository>();
		services.AddTransient<ILikeRepository, LikeRepository>();
		services.AddTransient<IUnitRepository, UnitRepository>();
		services.AddTransient<IRecipeTagRepository, RecipeTagRepository>();
		return services;
	}
	private static IServiceCollection AddExternalServices(this IServiceCollection services, IConfiguration configuration)
	{
        var blobUrl = configuration.GetValue<string>("AzureBlob:Url");
        var container = configuration.GetValue<string>("AzureBlob:Container");

        services.AddSingleton<IImageStorage>(new AzureBlobImageStorage(blobUrl, container));
        return services;
	}

	private static IServiceCollection AddAuthentication(this IServiceCollection services)
	{
		services.AddCascadingAuthenticationState();
		services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

        //services.AddAuthentication(options =>
        //{
        //	options.DefaultScheme = IdentityConstants.ApplicationScheme;
        //	options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
        //})
        //.AddIdentityCookies();

        services
			.AddAuthentication(IdentityConstants.ApplicationScheme)
			.AddIdentityCookies();

        services.AddIdentityCore<ApplicationUser>(options =>
			{
				options.Password.RequireDigit = true;
				// TODO kolla fler inställningar
			})
			.AddRoles<IdentityRole>()
			.AddEntityFrameworkStores<ApplicationDbContext>()
			.AddSignInManager()
			.AddDefaultTokenProviders();

		return services;
	}
}