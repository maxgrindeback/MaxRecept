namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Image
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int SortOrder { get; set; }
}