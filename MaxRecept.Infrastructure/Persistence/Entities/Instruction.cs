using System.Text.Json.Serialization;

namespace MaxRecept.Infrastructure.Persistence.Entities;

public class Instruction
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    [JsonIgnore]
    public Recipe Recipe { get; set; } = null!;
    public IEnumerable<Step> Steps { get; set; } = [];
}
