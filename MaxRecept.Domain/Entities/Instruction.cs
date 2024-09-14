using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Domain.Entities;

public class Instruction
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    [JsonIgnore]
    public virtual Recipe? Recipe { get; set; }

    [Required]
    public virtual IEnumerable<Step>? Steps { get; set; }
}
