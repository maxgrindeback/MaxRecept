using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class InstructionViewModel
{
    public int Id { get; set; }
    public int RecipeId { get; set; }

    [Required(ErrorMessage = "At least one step is required.")]
    public IEnumerable<StepViewModel>? Steps { get; set; }
}
