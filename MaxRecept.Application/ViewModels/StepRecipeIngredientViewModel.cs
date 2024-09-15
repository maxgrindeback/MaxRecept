using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class StepViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Step number is required")]
    public int StepNumber { get; set; }

    [Required(ErrorMessage = "Step instructions are required")]
    public string? Text { get; set; }

    public InstructionViewModel? Instruction { get; set; }

    public IEnumerable<StepRecipeIngredientViewModel>? StepRecipeIngredients { get; set; }
}
