namespace MaxRecept.Domain.DTOs;

public class ViewRecipeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<RecipeIngredientSetDto> RecipeIngredientSets { get; set; } = new List<RecipeIngredientSetDto>();
    public List<InstructionDto> Instructions { get; set; } = new List<InstructionDto>();
    public List<ImageDto> Images { get; set; } = new List<ImageDto>();
    public DateTime CreatedDateUtc { get; set; }
    public DateTime ModifiedDateUtc { get; set; }
	public ApplicationUserDto CreatedByUser { get; set; }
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
    public List<RecipeTagDto> RecipeTags { get; set; } = new List<RecipeTagDto>();
    public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
}