namespace MaxRecept.Application.ViewModels;

public class StepRecipeIngredientViewModel
{
    public int Id { get; set; }

    public int StepId { get; set; }
    public StepViewModel? Step { get; set; }

    public int RecipeIngredientId { get; set; }
    public RecipeIngredientViewModel? RecipeIngredient { get; set; }
}