using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;

namespace MaxRecept.Application.Mappers;


public class RecipeMapper
{
    public static void ConfigureMappings()
    {
        #region Entity → DTO

        // Convert join table ids to list
        TypeAdapterConfig<Step, StepDto>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredientIds,
                 src => src.StepRecipeIngredients.Select(sri => sri.RecipeIngredientId));

        // Map derived ingredients
        TypeAdapterConfig<RecipeIngredient, RecipeIngredientDto>
            .NewConfig()
            .Include<RecipeAsIngredient, RecipeAsIngredientDto>()
            .Include<IngredientAsIngredient, IngredientAsIngredientDto>();

        // Map recipe
        TypeAdapterConfig<Recipe, ViewRecipeDto>
            .NewConfig()
            .Map(dest => dest.RecipeTags,
                src => src.RecipeRecipeTags
                    .Select(rrt => rrt.RecipeTag)
                    .Where(rt => rt != null)); // just in case

        TypeAdapterConfig<Recipe, EditRecipeDto>
            .NewConfig()
            .Map(dest => dest.RecipeTags,
                src => src.RecipeRecipeTags
                    .Select(rrt => rrt.RecipeTag)
                    .Where(rt => rt != null)); // just in case

        TypeAdapterConfig<Recipe, RecipeSearchResultDto>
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


        #region DTO → Entity

        TypeAdapterConfig<StepDto, Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredients,
                 src => src.StepRecipeIngredientIds.Select(id => new StepRecipeIngredient { RecipeIngredientId = id }));

        // Map derived ingredients
        TypeAdapterConfig<RecipeIngredientDto, RecipeIngredient>
            .NewConfig()
            .Include<RecipeAsIngredientDto, RecipeAsIngredient>()
            .Include<IngredientAsIngredientDto, IngredientAsIngredient>()
            .Ignore(dest => dest.Unit)
            .Map(dest => dest.UnitId, src => src.Unit.Id);

        // Map recipe
        TypeAdapterConfig<ViewRecipeDto, Recipe>
            .NewConfig()
            .Map(dest => dest.RecipeRecipeTags,
                 src => src.RecipeTags
                           .Select(tag => new RecipeRecipeTag
                           {
                               RecipeTagId = tag.Id
                           }));

        TypeAdapterConfig<EditRecipeDto, Recipe>
            .NewConfig()
            .Ignore(dest => dest.RecipeIngredientSets)
            .Ignore(dest => dest.Instructions)
            .Ignore(dest => dest.Images)
            .Ignore(dest => dest.RecipeRecipeTags)
            .Ignore(dest => dest.CreatedByUser);

        //TypeAdapterConfig<RecipeIngredientSetDto, RecipeIngredientSet>
        //    .NewConfig()
        //    .Map(dest => dest.RecipeIngredients, src => (src.RecipeIngredients ?? new List<RecipeIngredientDto>()).Adapt<List<RecipeIngredient>>());

        TypeAdapterConfig<RecipeIngredientSetDto, RecipeIngredientSet>
            .NewConfig()
                .Ignore(dest => dest.RecipeIngredients);

        //TypeAdapterConfig<EditRecipeDto, Recipe>
        //    .NewConfig()
        //    .Ignore(dest => dest.CreatedByUser)
        //    .Map(dest => dest.RecipeRecipeTags,
        //         src => src.RecipeTags.Select(tag => new RecipeRecipeTag { RecipeTagId = tag.Id }));

        //TypeAdapterConfig<EditRecipeDto, Recipe>
        //    .NewConfig()
        //    .Map(dest => dest.RecipeRecipeTags,
        //         src => src.RecipeTags
        //                   .Select(tag => new RecipeRecipeTag
        //                   {
        //                       RecipeTagId = tag.Id
        //                   }));

        #endregion
    }
}
