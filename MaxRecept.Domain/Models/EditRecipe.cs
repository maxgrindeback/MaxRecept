namespace MaxRecept.Domain.Models;

public class EditRecipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<RecipeIngredientSet> RecipeIngredientSets { get; set; } = new List<RecipeIngredientSet>();
    public List<Instruction> Instructions { get; set; } = new List<Instruction>();
    public List<Image> Images { get; set; } = new List<Image>();
    public DateTime CreatedDateUtc { get; set; }
    public DateTime ModifiedDateUtc { get; set; }
	public ApplicationUser CreatedByUser { get; set; }
	public string CreatedByUserId { get; set; } = string.Empty;
	public int Servings { get; set; }
    public int ActiveMinutes { get; set; }
    public int TotalMinutes { get; set; }
    public List<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();
}