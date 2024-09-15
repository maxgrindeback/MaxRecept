using MaxRecept.WebUI.Models;

namespace MaxRecept.Domain.Models;

public class Instruction
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public IEnumerable<Step>? Steps { get; set; }
}