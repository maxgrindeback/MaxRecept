using static System.Net.Mime.MediaTypeNames;

namespace MaxRecept.Domain.Models;

public class Recipe
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public IEnumerable<RecipeIngredient>? Ingredients { get; set; }
    public Instruction? Instruction { get; set; }
    public IEnumerable<Image>? Images { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}