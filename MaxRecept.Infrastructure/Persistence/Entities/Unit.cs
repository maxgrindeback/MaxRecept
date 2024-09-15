using MaxRecept.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Unit
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Unit name is required.")]
    [StringLength(20)]
    public string? Name { get; set; }

    public double ConversionFactor { get; set; }

    [Required]
    public UnitType Type { get; set; }
}
