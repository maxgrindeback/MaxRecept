namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Image
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public byte[]? Content { get; set; }
    public DateTime UploadDate { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}