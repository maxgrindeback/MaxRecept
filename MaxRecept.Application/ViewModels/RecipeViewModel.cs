using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class RecipeViewModel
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
    public IEnumerable<RecipeIngredientViewModel>? Ingredients { get; set; }

    [Required(ErrorMessage = "Instructions are required.")]
    public InstructionViewModel? Instruction { get; set; }

    public IEnumerable<ImageViewModel>? Images { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}