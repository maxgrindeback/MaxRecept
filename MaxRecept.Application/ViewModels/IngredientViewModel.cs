using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class IngredientViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrediensnamn är ett krav")]
    [StringLength(100, ErrorMessage = "Ingrediensnamn får inte vara längre än 100 tecken")]
    public string Name { get; set; } = string.Empty;
}
