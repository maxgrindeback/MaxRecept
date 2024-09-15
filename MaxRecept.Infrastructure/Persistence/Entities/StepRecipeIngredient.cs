namespace MaxRecept.Infrastructure.Persistence.Entities;

public class StepRecipeIngredient
{
    public int Id { get; set; }

    public int StepId { get; set; }
    public virtual Step? Step { get; set; }

    public int RecipeIngredientId { get; set; }
    public virtual RecipeIngredient? RecipeIngredient { get; set; }
}
