using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Domain.Entities;

public class Step
{
    public int Id { get; set; }
    public int InstructionId { get; set; }

    [Required(ErrorMessage = "Step number is required")]
    public int StepNumber { get; set; }

    [JsonIgnore]
    public virtual Instruction? Instruction { get; set; }

    [Required(ErrorMessage = "Step instructions are required")]
    public string? Text { get; set; }

    public virtual IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }
}
