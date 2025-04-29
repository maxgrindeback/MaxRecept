namespace MaxRecept.Domain.DTOs;

public class IngredientDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IngredientCategoryId { get; set; }
}