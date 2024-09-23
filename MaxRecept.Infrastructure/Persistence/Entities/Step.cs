using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Step
{
    public int Id { get; set; }
    public int StepNumber { get; set; }

    [MaxLength(500)]
    public string Text { get; set; } = string.Empty;
    public int InstructionId { get; set; }
    public Instruction Instruction { get; set; } = null!;
    public IEnumerable<StepRecipeIngredient> StepRecipeIngredients { get; set; } = new List<StepRecipeIngredient>();
}