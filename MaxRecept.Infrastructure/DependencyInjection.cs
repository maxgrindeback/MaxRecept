using MaxRecept.Application.Services;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence;
using MaxRecept.Infrastructure.Persistence.Repositories;
using MaxRecept.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MaxRecept.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddTransient<IRecipeRepository, RecipeRepository>();
        services.AddTransient<IRecipeService, RecipeService>();

        return services;
    }
}