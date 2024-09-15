using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Step
{
    public int Id { get; set; }
    public int InstructionId { get; set; }

    public int StepNumber { get; set; }

    public string? Text { get; set; }

    public virtual Instruction? Instruction { get; set; }

    public virtual IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }
}
