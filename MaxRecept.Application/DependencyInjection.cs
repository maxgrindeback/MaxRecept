using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MaxRecept.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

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

        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(assembly));
         
        return services;
    }
}
