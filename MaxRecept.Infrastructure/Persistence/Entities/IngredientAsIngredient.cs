namespace MaxRecept.Infrastructure.Persistence.Entities;

public class IngredientAsIngredient : RecipeIngredient
{
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
}
