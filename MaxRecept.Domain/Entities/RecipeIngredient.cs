using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Domain.Entities;

public abstract class RecipeIngredient
{
    public int Id { get; set; }

    [JsonIgnore]
    public int RecipeId { get; set; }

    public int UnitId { get; set; }

    [JsonIgnore]
    public virtual Recipe? Recipe { get; set; }

    [Required(ErrorMessage = "Ingredient quantity is required")]
    [Range(0, int.MaxValue)]
    public float? Quantity { get; set; }

    [Required(ErrorMessage = "Ingredient unit is required")]
    public virtual Unit? Unit { get; set; }

    [JsonIgnore]
    public virtual IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }

}
