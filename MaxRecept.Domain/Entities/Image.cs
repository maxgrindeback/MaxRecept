using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaxRecept.Domain.Entities;

public class Image
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public byte[]? Content { get; set; }
    public DateTime UploadDate { get; set; }

    [JsonIgnore]
    public int RecipeId { get; set; }

    [JsonIgnore]
    public virtual Recipe? Recipe { get; set; }
}