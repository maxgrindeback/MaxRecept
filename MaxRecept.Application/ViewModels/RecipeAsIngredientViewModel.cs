using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class RecipeAsIngredientViewModel : RecipeIngredientViewModel
{
    [Required(ErrorMessage = "Used recipe is required.")]
    public int UsedRecipeId { get; set; }

    public RecipeViewModel? UsedRecipe { get; set; }
}