using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class IngredientAsIngredientViewModel : RecipeIngredientViewModel
{
    [Required(ErrorMessage = "Ingredient ID is required.")]
    public int? IngredientId { get; set; }

    public IngredientViewModel? Ingredient { get; set; }
}
