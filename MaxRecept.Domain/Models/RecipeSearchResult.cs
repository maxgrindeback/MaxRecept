namespace MaxRecept.Domain.Models;

public class RecipeSearchResult
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Image? Image { get; set; }
	public ApplicationUser? CreatedByUser { get; set; }
    public int ActiveMinutes { get; set; }
    public double Rating { get; set; }
    public int NumberOfRatings { get; set; }
}