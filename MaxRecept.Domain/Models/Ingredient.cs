namespace MaxRecept.Domain.Models;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IngredientCategoryId { get; set; }
}