using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Infrastructure.Persistence.Entities;

[Table("RecipeAsIngredients")]
public class RecipeAsIngredient : RecipeIngredient
{
    public int UsedRecipeId { get; set; }

    [ForeignKey("UsedRecipeId")]
    public virtual Recipe? UsedRecipe { get; set; }
}