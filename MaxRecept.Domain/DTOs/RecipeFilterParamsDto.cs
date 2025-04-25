namespace MaxRecept.Domain.DTOs;

public class RecipeFilterParamsDto
{
    public string Query { get; set; } = string.Empty;
    public bool OnlyLiked { get; set; } = false;
    public int SortBy { get; set; }
    public int SortOrder { get; set; }
    public IEnumerable<int> RecipeTagIds { get; set; } = [];
    public IEnumerable<int> IngredientIds { get; set; } = [];
    public bool MatchAllIngredients { get; set; } = false;
}