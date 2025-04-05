using MaxRecept.Domain.Models;

namespace MaxRecept.Domain.DTOs;
public class PublicUserInfo
{
    public string UserName { get; set; } = string.Empty;
    public IEnumerable<RecipeSearchResult> UserRecipes { get; set; } = [];
}
