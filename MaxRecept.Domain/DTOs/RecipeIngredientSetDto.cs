namespace MaxRecept.Domain.DTOs;

public class RecipeIngredientSetDto
{
    public int Id { get; set; }
    public string? Title { get; set; } = string.Empty;
    public List<RecipeIngredientDto> RecipeIngredients { get; set; } = new List<RecipeIngredientDto>();
}