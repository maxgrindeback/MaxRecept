using static System.Net.Mime.MediaTypeNames;

namespace MaxRecept.Domain.Models;

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IEnumerable<RecipeIngredient> Ingredients { get; set; } = new List<RecipeIngredient>();
    public Instruction? Instruction { get; set; }
    public IEnumerable<Image> Images { get; set; } = new List<Image>();
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}