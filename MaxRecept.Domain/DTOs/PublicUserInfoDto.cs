namespace MaxRecept.Domain.DTOs;
public class PublicUserInfoDto
{
    public string UserName { get; set; } = string.Empty;
    public IEnumerable<RecipeSearchResultDto> UserRecipes { get; set; } = [];
}
