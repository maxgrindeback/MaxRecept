using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Infrastructure.Persistence.Entities.Recipe;
public class Comment
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public string? UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public int? ParentId { get; set; }
    public bool IsDeleted{ get; set; }

    [MaxLength(1000)]
    public string Text { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? DisplayName { get; set; }

    [MaxLength(45)]
    public string? IpAddress { get; set; }
}