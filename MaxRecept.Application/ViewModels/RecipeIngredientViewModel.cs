using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public abstract class RecipeIngredientViewModel
{
    public int Id { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Mängd måste vara ett positivt värde")]
    public double Quantity { get; set; }

    [Required(ErrorMessage = "Enhet är ett krav")]
    public UnitViewModel? Unit { get; set; }
}
