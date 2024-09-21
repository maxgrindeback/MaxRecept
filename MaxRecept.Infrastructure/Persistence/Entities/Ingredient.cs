using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Ingredient
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}