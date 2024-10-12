using MaxRecept.Infrastructure.Persistence.Entities.Identity;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class UserRecipe
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
	public string UserId { get; set; } = null!;
	public ApplicationUser User { get; set; } = null!;
}