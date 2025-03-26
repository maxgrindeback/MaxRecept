using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;

public class Recipe
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    public IEnumerable<RecipeIngredientSet> RecipeIngredientSets { get; set; } = new List<RecipeIngredientSet>();
    public IEnumerable<Instruction> Instructions { get; set; } = new List<Instruction>();
    public IEnumerable<Image> Images { get; set; } = new List<Image>();
    public DateTime CreatedDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedDateUtc { get; set; } = DateTime.UtcNow;
    public int Servings { get; set; }
	public string CreatedByUserId { get; set; } = null!;
	public ApplicationUser CreatedByUser { get; set; } = null!;
    public IEnumerable<Rating> Ratings { get; set; } = new List<Rating>();
    public IEnumerable<RecipeNote> RecipeNotes { get; set; } = new List<RecipeNote>();
    public int ActiveMinutes { get; set; }
    public int TotalMinutes { get; set; }
    public IEnumerable<RecipeRecipeTag> RecipeRecipeTags { get; set; } = new List<RecipeRecipeTag>();
    public IEnumerable<Comment> Comments { get; set; } = new List<Comment>();
}