namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Image
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public byte[]? Content { get; set; }
    public DateTime UploadDate { get; set; }
    public int RecipeId { get; set; }
    public virtual Recipe? Recipe { get; set; }
}