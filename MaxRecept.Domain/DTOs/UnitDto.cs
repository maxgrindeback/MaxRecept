using MaxRecept.Domain.Enums;

namespace MaxRecept.Domain.DTOs;

public class UnitDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double ConversionFactor { get; set; }
    public UnitType Type { get; set; }
}