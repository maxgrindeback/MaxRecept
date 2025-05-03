namespace MaxRecept.Domain.DTOs;

public class EditRecipeDto : RecipeDto
{
	public string CreatedByUserId { get; set; } = string.Empty;
}