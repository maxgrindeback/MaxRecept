namespace MaxRecept.Domain.DTOs;

public abstract class RecipeIngredientDto
{
    public int Id { get; set; }
    public int SortOrder { get; set; }
	public double Quantity { get; set; }
	public UnitDto? Unit { get; set; }
}