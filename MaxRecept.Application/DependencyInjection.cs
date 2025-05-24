using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using MaxRecept.Application.Validation;
using FluentValidation;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(assembly));
        AddServices(services);
        AddValidation(services);
        
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddTransient<IRecipeService, RecipeService>();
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

    public static IServiceCollection AddValidation(this IServiceCollection services)
    {
        services.AddScoped<IValidator<RecipeDto>, RecipeDtoValidator>();
        services.AddScoped<IValidator<RecipeIngredientDto>, RecipeIngredientDtoValidator>();
        return services;
    }
}
