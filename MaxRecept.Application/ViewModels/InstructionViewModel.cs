using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class InstructionViewModel
{
    public int Id { get; set; }

    //TODO validering, minst ett steg
    public IEnumerable<StepViewModel> Steps { get; set; } = new List<StepViewModel>();
}
