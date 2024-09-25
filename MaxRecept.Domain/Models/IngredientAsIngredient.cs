namespace MaxRecept.Domain.Models;

public class IngredientAsIngredient : RecipeIngredient
{
    public Ingredient? Ingredient { get; set; }
}