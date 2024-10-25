namespace MaxRecept.Domain.Models;

public class Instruction
{
    public int Id { get; set; }
    public List<Step> Steps { get; set; } = new List<Step>();
}