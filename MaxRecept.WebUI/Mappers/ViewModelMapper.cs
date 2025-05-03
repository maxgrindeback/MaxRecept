using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.ViewModels;
using System.Collections.Generic;

namespace MaxRecept.WebUI.Mappers;

public class ViewModelMapper
{
    public static void ConfigureMappings()
    {
        //TypeAdapterConfig<ViewRecipeDto, ViewRecipeViewModel>
        //    .NewConfig()
        //    .Map(dest => dest.RecipeIngredientSets,
        //         src => src.RecipeIngredientSets.Adapt < List < RecipeIngredientSetViewModel >>> ());
        TypeAdapterConfig<RecipeIngredientDto, RecipeIngredientDto> // TODO används detta?
            .NewConfig()
            .Include<IngredientAsIngredientDto, IngredientAsIngredientDto>()
            .Include<RecipeAsIngredientDto, RecipeAsIngredientDto>();
    }
}
