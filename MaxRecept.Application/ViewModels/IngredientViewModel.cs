using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class IngredientViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingredient name is required.")]
    [StringLength(50, ErrorMessage = "Ingredient name cannot exceed 50 characters.")]
    public string? Name { get; set; }
}
