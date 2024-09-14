using System.ComponentModel.DataAnnotations;

namespace MaxRecept.WebUI.Models;

public class Step
{
    public int Id { get; set; }

    public int InstructionId { get; set; }

    [Required(ErrorMessage = "Step number is required")]
    public int StepNumber { get; set; }

    [Required(ErrorMessage = "Step instructions are required")]
    public string Text { get; set; } = string.Empty;

    public InstructionViewModel? Instruction { get; set; }

    public IEnumerable<StepRecipeIngredientViewModel>? StepRecipeIngredients { get; set; }
}