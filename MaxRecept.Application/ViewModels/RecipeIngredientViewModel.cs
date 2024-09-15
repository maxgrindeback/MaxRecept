using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public abstract class RecipeIngredientViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Recipe is required.")]
    public int RecipeId { get; set; }

    [Required(ErrorMessage = "Ingredient quantity is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be a positive value.")]
    public float? Quantity { get; set; }

    [Required(ErrorMessage = "Ingredient unit is required.")]
    public UnitViewModel? Unit { get; set; }

    public IEnumerable<StepRecipeIngredientViewModel>? StepRecipeIngredients { get; set; }
}
