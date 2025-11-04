using FluentValidation;
using MaxRecept.Application.Validation;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.WebUI.IdentityTest;
using Microsoft.AspNetCore.Identity;

namespace MaxRecept.WebUI;

public static class DependencyInjection
{
    public static IServiceCollection AddWebUI(this IServiceCollection services)
    {
        //services.AddScoped<IdentityRedirectManager>();
        //services.AddScoped<IdentityUserAccessor>();
        //services.AddScoped<IdentityNoOpEmailSender>();

        //services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

        services.AddScoped<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();


        services.AddValidatorsFromAssemblyContaining<RecipeDtoValidator>();
        services.AddValidatorsFromAssemblyContaining<RecipeIngredientDtoValidator>();
        return services;
    }
}