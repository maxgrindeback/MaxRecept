using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Ingredient
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public int IngredientCategoryId { get; set; }
    public IngredientCategory IngredientCategory { get; set; } = null!;
}