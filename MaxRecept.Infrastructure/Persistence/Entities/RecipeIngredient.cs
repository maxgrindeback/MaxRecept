namespace MaxRecept.Infrastructure.Persistence.Entities;

public abstract class RecipeIngredient
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int UnitId { get; set; }

    public virtual Recipe? Recipe { get; set; }

    public float? Quantity { get; set; }

    public virtual Unit? Unit { get; set; }

    public virtual IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }
}