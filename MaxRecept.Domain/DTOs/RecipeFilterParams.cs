namespace MaxRecept.Domain.DTOs;

public class RecipeFilterParams
{
    public string Query { get; set; } = string.Empty;
    public bool OnlyLiked { get; set; } = false;
}