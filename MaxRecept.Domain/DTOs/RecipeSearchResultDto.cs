namespace MaxRecept.Domain.DTOs;

public class RecipeSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ImageDto? Image { get; set; }
	public ApplicationUserDto? CreatedByUser { get; set; }
    public int ActiveMinutes { get; set; }
    public double Rating { get; set; }
    public int NumberOfRatings { get; set; }
    public List<string> RecipeTags { get; set; } = [];
}