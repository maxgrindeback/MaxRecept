using Mapster;
using MaxRecept.Application.ViewModels;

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

        #region DTO/ViewModel

        // Map derived ingredients
        TypeAdapterConfig<Domain.Models.RecipeIngredient, RecipeIngredientViewModel>.NewConfig()
                .Include<Domain.Models.RecipeAsIngredient, RecipeAsIngredientViewModel>()
                .Include<Domain.Models.IngredientAsIngredient, IngredientAsIngredientViewModel>();
        #endregion
    }
}
