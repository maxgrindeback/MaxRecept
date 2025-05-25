namespace MaxRecept.Domain.DTOs;

public class RecipeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<RecipeIngredientSetDto> RecipeIngredientSets { get; set; } = new List<RecipeIngredientSetDto>();
    public List<InstructionDto> Instructions { get; set; } = new List<InstructionDto>();
    public List<ImageDto> Images { get; set; } = new List<ImageDto>();
    public DateTime CreatedDateUtc { get; set; }
    public DateTime ModifiedDateUtc { get; set; }
    public int Servings { get; set; }
    public int ActiveMinutes { get; set; }
    public int TotalMinutes { get; set; }
    public List<RecipeTagDto> RecipeTags { get; set; } = new List<RecipeTagDto>();
    public string CreatedByUserId { get; set; } = string.Empty; // TODO ta bort? kan hämtas från service istället och skickas med separat till repository
}