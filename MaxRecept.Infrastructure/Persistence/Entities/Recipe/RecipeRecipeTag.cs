namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class RecipeRecipeTag
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int RecipeTagId { get; set; }
    public RecipeTag RecipeTag { get; set; } = null!;
}
