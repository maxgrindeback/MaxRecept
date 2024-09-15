namespace MaxRecept.Domain.Models;

public class IngredientAsIngredient : RecipeIngredient
{
    public int? IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
}