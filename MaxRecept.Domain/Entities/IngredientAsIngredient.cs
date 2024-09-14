using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Domain.Entities;

[Table("IngredientAsIngredients")]
public class IngredientAsIngredient : RecipeIngredient
{
    [Required]
    public int? IngredientId { get; set; }

    [ForeignKey("IngredientId")]
    public virtual Ingredient? Ingredient { get; set; }
}
