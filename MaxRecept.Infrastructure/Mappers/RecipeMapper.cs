using Mapster;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;

namespace MaxRecept.Application.Mappers;


public class RecipeMapper
{
    public static void ConfigureMappings()
    {
        #region Entity → Domain

        // Convert join table ids to list
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Step, Domain.Models.Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredientIds,
                 src => src.StepRecipeIngredients.Select(sri => sri.RecipeIngredientId));

        // Map derived ingredients
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.RecipeIngredient, Domain.Models.RecipeIngredient>
            .NewConfig()
            .Include<Infrastructure.Persistence.Entities.Recipe.RecipeAsIngredient, Domain.Models.RecipeAsIngredient>()
            .Include<Infrastructure.Persistence.Entities.Recipe.IngredientAsIngredient, Domain.Models.IngredientAsIngredient>();

        // Map recipe
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Recipe, Domain.Models.ViewRecipe>
            .NewConfig()
            .Map(dest => dest.RecipeNote,
                 src => src.RecipeNotes.OrderBy(x => x.Id).Select(x => x.Note).FirstOrDefault())
            .Map(dest => dest.RecipeTags,
                src => src.RecipeRecipeTags
                    .Select(rrt => rrt.RecipeTag)
                    .Where(rt => rt != null)); // just in case

        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Recipe, Domain.Models.EditRecipe>
            .NewConfig()
            .Map(dest => dest.RecipeTags,
                src => src.RecipeRecipeTags
                    .Select(rrt => rrt.RecipeTag)
                    .Where(rt => rt != null)); // just in case

        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Recipe, Domain.Models.RecipeSearchResult>
            .NewConfig()
            .Map(dest => dest.Image,
                src => src.Images.FirstOrDefault())
                        .Map(dest => dest.Rating, // Calculate average rating 
                 src => src.Ratings
                           .Where(r => r.Value >= 1 && r.Value <= 5)
                           .Any()
                      ? src.Ratings.Where(r => r.Value >= 1 && r.Value <= 5).Average(r => r.Value)
                      : 0)
            .Map(dest => dest.NumberOfRatings,
                 src => src.Ratings.Count(r => r.Value >= 1 && r.Value <= 5));

        //TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Comment, Comment>.NewConfig()
        //    .Ignore(dest => dest); // We’ll handle that manually
        #endregion


        #region Domain → Entity

        TypeAdapterConfig<Domain.Models.Step, Infrastructure.Persistence.Entities.Recipe.Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredients,
                 src => src.StepRecipeIngredientIds.Select(id => new StepRecipeIngredient { RecipeIngredientId = id }));

        // Map derived ingredients
        TypeAdapterConfig<Domain.Models.RecipeIngredient, Infrastructure.Persistence.Entities.Recipe.RecipeIngredient>
            .NewConfig()
            .Include<Domain.Models.RecipeAsIngredient, Infrastructure.Persistence.Entities.Recipe.RecipeAsIngredient>()
            .Include<Domain.Models.IngredientAsIngredient, Infrastructure.Persistence.Entities.Recipe.IngredientAsIngredient>();

        // Map recipe
        TypeAdapterConfig<Domain.Models.ViewRecipe, Infrastructure.Persistence.Entities.Recipe.Recipe>
            .NewConfig()
            .Map(dest => dest.RecipeRecipeTags,
                 src => src.RecipeTags
                           .Select(tag => new RecipeRecipeTag
                           {
                               RecipeTagId = tag.Id
                           }));

        TypeAdapterConfig<Domain.Models.EditRecipe, Infrastructure.Persistence.Entities.Recipe.Recipe>
            .NewConfig()
            .Map(dest => dest.RecipeRecipeTags,
                 src => src.RecipeTags
                           .Select(tag => new RecipeRecipeTag
                           {
                               RecipeTagId = tag.Id
                           }));

        #endregion
    }
}
