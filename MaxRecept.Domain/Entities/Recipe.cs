using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MaxRecept.Domain.Entities;

public class Recipe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Ingredients are required.")]
    [MaxLength(100)]
    public virtual IEnumerable<RecipeIngredient>? Ingredients { get; set; }

    [Required(ErrorMessage = "Instructions are required.")]
    public virtual Instruction? Instruction { get; set; }

    public virtual IEnumerable<Image>? Images { get; set; }

    //[JsonIgnore]
    //public virtual List<ApplicationUser> ApplicationUsers { get; set; } = new List<ApplicationUser>();

    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; } = DateTime.Now;
}
