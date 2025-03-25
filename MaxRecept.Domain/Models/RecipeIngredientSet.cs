namespace MaxRecept.Domain.Models;

public class RecipeIngredientSet
{
    public int Id { get; set; }
    public string? Title { get; set; } = string.Empty;
    public List<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}