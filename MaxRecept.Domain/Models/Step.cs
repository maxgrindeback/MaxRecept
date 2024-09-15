namespace MaxRecept.Domain.Models;

public class Step
{
    public int Id { get; set; }
    public int InstructionId { get; set; }
    public int StepNumber { get; set; }
    public string? Text { get; set; }
    public Instruction? Instruction { get; set; }
    public IEnumerable<StepRecipeIngredient>? StepRecipeIngredients { get; set; }
}