using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Domain.Entities;

[Table("RecipeAsIngredients")]
public class RecipeAsIngredient : RecipeIngredient
{
    [Required]
    public int UsedRecipeId { get; set; }

    [ForeignKey("UsedRecipeId")]
    public virtual Recipe? UsedRecipe { get; set; }
}
