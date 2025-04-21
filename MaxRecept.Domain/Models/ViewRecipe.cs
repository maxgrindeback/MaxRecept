namespace MaxRecept.Domain.Models;

public class ViewRecipe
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

    //public int Servings { get; set; }
    private int _servings;
	public int Servings
	{
		get => _servings;
		set
		{
			_servings = value;
			SelectedServings = _servings.ToString();
		}
	}
	public string SelectedServings { get; set; } = string.Empty;
	public string RecipeNote { get; set; } = string.Empty;
    public int ActiveMinutes { get; set; }
    public int TotalMinutes { get; set; }
    public List<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();
    public List<Comment> Comments { get; set; } = new List<Comment>();
}