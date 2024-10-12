using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class RecipeAsIngredient : RecipeIngredient
{
    public int UsedRecipeId { get; set; }

    [ForeignKey("UsedRecipeId")]
    public Recipe UsedRecipe { get; set; } = null!;
}