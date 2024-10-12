using MaxRecept.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Unit
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public double ConversionFactor { get; set; }
    public UnitType Type { get; set; }
}