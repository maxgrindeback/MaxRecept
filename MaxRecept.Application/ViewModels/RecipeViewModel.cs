using MaxRecept.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class RecipeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name är ett krav")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Beskrivning är ett krav")]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingredienser är ett krav")]
    public ICollection<RecipeIngredientViewModel> RecipeIngredients { get; set; } = new List<RecipeIngredientViewModel>();

    [Required(ErrorMessage = "Instruktioner är ett krav")]
    public InstructionViewModel? Instruction { get; set; }
    public List<ImageViewModel> Images { get; set; } = new List<ImageViewModel>();
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
	public ApplicationUser? CreatedByUser { get; set; }

	private int _servings;
	public int Servings
	{
		get => _servings;
		set
		{
			_servings = value;
			SelectedServings = _servings.ToString();
		}
	}
    public string SelectedServings { get; set; } = string.Empty;
}