namespace MaxRecept.Domain.Models;

public abstract class RecipeIngredient
{
    public int Id { get; set; }
    public double Quantity { get; set; }
    public Unit? Unit { get; set; }
}