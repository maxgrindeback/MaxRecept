using Mapster;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;

namespace MaxRecept.Application.Mappers;


public class RecipeMapper
{
    public static void ConfigureMappings()
    {
        #region Entity/DTO

        // Convert join table ids to list
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.Step, Domain.Models.Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredientIds,
                 src => src.StepRecipeIngredients.Select(sri => sri.RecipeIngredientId));

        // Map derived ingredients
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Recipe.RecipeIngredient, Domain.Models.RecipeIngredient>.NewConfig()
                .Include<Infrastructure.Persistence.Entities.Recipe.RecipeAsIngredient, Domain.Models.RecipeAsIngredient>()
                .Include<Infrastructure.Persistence.Entities.Recipe.IngredientAsIngredient, Domain.Models.IngredientAsIngredient>();
        #endregion

        #region
        TypeAdapterConfig<Domain.Models.Step, Infrastructure.Persistence.Entities.Recipe.Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredients,
                 src => src.StepRecipeIngredientIds.Select(id => new StepRecipeIngredient { RecipeIngredientId = id }));

        TypeAdapterConfig<Domain.Models.RecipeIngredient, Infrastructure.Persistence.Entities.Recipe.RecipeIngredient>
            .NewConfig()
            .Include<Domain.Models.RecipeAsIngredient, Infrastructure.Persistence.Entities.Recipe.RecipeAsIngredient>()
            .Include<Domain.Models.IngredientAsIngredient, Infrastructure.Persistence.Entities.Recipe.IngredientAsIngredient>();
        #endregion
    }
}
