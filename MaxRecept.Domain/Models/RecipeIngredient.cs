namespace MaxRecept.Domain.Models;

public abstract class RecipeIngredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int UnitId { get; set; }

    public float? Quantity { get; set; }

    public Unit? Unit { get; set; }

    public IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }
}