namespace MaxRecept.Domain.Models;

public class RecipeAsIngredient : RecipeIngredient
{
    public int UsedRecipeId { get; set; }
    public Recipe? UsedRecipe { get; set; }
}