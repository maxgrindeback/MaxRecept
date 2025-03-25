using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class RecipeTag
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string? TagName { get; set; } = string.Empty;
}