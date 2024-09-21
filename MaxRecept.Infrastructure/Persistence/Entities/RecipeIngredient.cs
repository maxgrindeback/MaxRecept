namespace MaxRecept.Infrastructure.Persistence.Entities;

public abstract class RecipeIngredient
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public double Quantity { get; set; }
    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public IEnumerable<Step> Steps { get; } = [];
}