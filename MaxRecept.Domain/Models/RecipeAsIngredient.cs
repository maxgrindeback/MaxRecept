namespace MaxRecept.Domain.Models;

public class RecipeAsIngredient : RecipeIngredient
{
    public ViewRecipe? UsedRecipe { get; set; }
}