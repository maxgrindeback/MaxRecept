using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Step
{
    public int Id { get; set; }
    public int StepNumber { get; set; }

    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;
    public int InstructionId { get; set; }
    public Instruction Instruction { get; set; } = null!;
    public ICollection<StepRecipeIngredient> StepRecipeIngredients { get; set; } = new List<StepRecipeIngredient>();

    [MaxLength(200)]
    public string ImageUrl { get; set; } = string.Empty;
}