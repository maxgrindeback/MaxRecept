namespace MaxRecept.Domain.Models;

public class RecipeAsIngredient : RecipeIngredient
{
    public Recipe? UsedRecipe { get; set; }
}