namespace MaxRecept.Domain.DTOs;

public class RecipeAsIngredientDto : RecipeIngredientDto
{
    public ViewRecipeDto? UsedRecipe { get; set; }
}