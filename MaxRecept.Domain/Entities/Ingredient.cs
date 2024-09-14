using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Domain.Entities;

public class Ingredient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingredient name is required.")]
    [StringLength(50)]
    public string? Name { get; set; }
}