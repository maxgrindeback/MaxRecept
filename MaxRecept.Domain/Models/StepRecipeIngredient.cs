namespace MaxRecept.Domain.Models;

public class StepRecipeIngredient
{
    public int Id { get; set; }

    public int StepId { get; set; }
    public Step? Step { get; set; }

    public int RecipeIngredientId { get; set; }
    public RecipeIngredient? RecipeIngredient { get; set; }
}