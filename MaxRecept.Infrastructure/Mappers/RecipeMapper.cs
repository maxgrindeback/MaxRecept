using Mapster;

namespace MaxRecept.Application.Mappers;


public class RecipeMapper
{
    public static void ConfigureMappings()
    {
        #region Entity/DTO

        // Convert join table ids to list
        TypeAdapterConfig<Infrastructure.Persistence.Entities.Step, Domain.Models.Step>
            .NewConfig()
            .Map(dest => dest.StepRecipeIngredientIds,
                 src => src.StepRecipeIngredients.Select(sri => sri.RecipeIngredientId));

        // Map inherited ingredients
        TypeAdapterConfig<Infrastructure.Persistence.Entities.RecipeIngredient, Domain.Models.RecipeIngredient>.NewConfig()
                .Include<Infrastructure.Persistence.Entities.RecipeAsIngredient, Domain.Models.RecipeAsIngredient>()
                .Include<Infrastructure.Persistence.Entities.IngredientAsIngredient, Domain.Models.IngredientAsIngredient>();
        #endregion

        #region DTO/ViewModel

        // Map inherited ingredients
        TypeAdapterConfig<Infrastructure.Persistence.Entities.RecipeIngredient, Domain.Models.RecipeIngredient>.NewConfig()
                .Include<Infrastructure.Persistence.Entities.RecipeAsIngredient, Domain.Models.RecipeAsIngredient>()
                .Include<Infrastructure.Persistence.Entities.IngredientAsIngredient, Domain.Models.IngredientAsIngredient>();
        #endregion
    }
}
