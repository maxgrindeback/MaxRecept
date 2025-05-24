using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Domain.DTOs;

public abstract class RecipeIngredientDto
{
    public int Id { get; set; }
    public int SortOrder { get; set; }

    [Required(ErrorMessage = "Mängd är obligatoriskt.")]
    [Range(1, 9999, ErrorMessage = "Mängd måste vara mellan {1} och {2}.")]
    public double Quantity { get; set; }
	public UnitDto? Unit { get; set; }
}