namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public abstract class RecipeIngredient
{
    public int Id { get; set; }
    public int RecipeIngredientSetId { get; set; }
    public RecipeIngredientSet RecipeIngredientSet { get; set; } = null!;
    public double Quantity { get; set; }
    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public int SortOrder { get; set; }
}