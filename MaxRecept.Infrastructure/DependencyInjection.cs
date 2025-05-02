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
		services.AddDbContextFactory<ApplicationDbContext>(options =>
		{
			options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
		});
		return services;
	}

	private static IServiceCollection AddServices(this IServiceCollection services)
	{
		services.AddTransient<IRecipeService, RecipeService>();
		services.AddTransient<IIdentityService, IdentityService>();
		services.AddTransient<IUserService, UserService>();
		services.AddTransient<IIngredientService, IngredientService>();
		services.AddTransient<ICommentService, CommentService>();
		services.AddTransient<IRatingService, RatingService>();
		services.AddTransient<INoteService, NoteService>();
		services.AddTransient<ILikeService, LikeService>();
		services.AddTransient<IUnitService, UnitService>();
		services.AddTransient<IRecipeTagService, RecipeTagService>();
		services.AddTransient<IImageService, ImageService>();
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

		services.AddAuthentication(options =>
		{
			options.DefaultScheme = IdentityConstants.ApplicationScheme;
			options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
		})
		.AddIdentityCookies();

		services.AddIdentityCore<ApplicationUser>()
			.AddEntityFrameworkStores<ApplicationDbContext>()
			.AddSignInManager()
			.AddDefaultTokenProviders();

		return services;
	}
}