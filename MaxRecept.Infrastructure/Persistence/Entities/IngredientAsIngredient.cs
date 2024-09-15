using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Infrastructure.Persistence.Entities;

[Table("IngredientAsIngredients")]
public class IngredientAsIngredient : RecipeIngredient
{
    [Required]
    public int? IngredientId { get; set; }

    [ForeignKey("IngredientId")]
    public virtual Ingredient? Ingredient { get; set; }
}
