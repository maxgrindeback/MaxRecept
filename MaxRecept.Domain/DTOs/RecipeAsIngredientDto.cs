namespace MaxRecept.Domain.DTOs;

public class RecipeAsIngredientDto : RecipeIngredientDto
{
    public RecipeDto? UsedRecipe { get; set; }
}