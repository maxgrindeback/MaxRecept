namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class IngredientAsIngredient : RecipeIngredient
{
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
}