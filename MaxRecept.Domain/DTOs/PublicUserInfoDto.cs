namespace MaxRecept.Domain.DTOs;
public class PublicUserInfoDto
{
    public string UserName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public IEnumerable<RecipeSearchResultDto> UserRecipes { get; set; } = [];
}
