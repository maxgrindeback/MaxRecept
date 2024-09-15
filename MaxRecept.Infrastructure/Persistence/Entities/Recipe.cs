namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = null!; // Non-nullable means required??
    public string Description { get; set; } = null!;
    public virtual IEnumerable<RecipeIngredient>? Ingredients { get; set; }
    public virtual Instruction? Instruction { get; set; }
    public virtual IEnumerable<Image>? Images { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}
