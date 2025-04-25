namespace MaxRecept.Domain.DTOs;

public class InstructionDto
{
    public int Id { get; set; }
    public string? Title { get; set; } = string.Empty;
    public List<StepDto> Steps { get; set; } = new List<StepDto>();
}