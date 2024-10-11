namespace MaxRecept.Infrastructure.Persistence.Entities;

public class StepRecipeIngredient
{
    public int Id { get; set; }
    public int StepId { get; set; }
    public Step Step { get; set; } = null!;
    public int RecipeIngredientId { get; set; }
}
