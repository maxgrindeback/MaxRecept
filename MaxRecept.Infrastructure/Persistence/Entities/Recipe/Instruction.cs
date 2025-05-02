using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Instruction
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    [MaxLength(100)]
    public string? Title { get; set; } = string.Empty;
    public ICollection<Step> Steps { get; set; } = new List<Step>();
}
