using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public abstract class RecipeIngredientViewModel
{
    public int Id { get; set; }

    //[Range(0, int.MaxValue, ErrorMessage = "Mängd måste vara ett positivt värde")]
    //public double Quantity { get; set; }

	private double _quantity;

	[Range(0, int.MaxValue, ErrorMessage = "Mängd måste vara ett positivt värde")]
	public double Quantity
	{
		get => _quantity;
		set
		{
			_quantity = value;
			SelectedQuantity = _quantity;
		}
	}
	public double SelectedQuantity { get; set; }

	//[Required(ErrorMessage = "Enhet är ett krav")]
	//   public UnitViewModel? Unit { get; set; }



	private UnitViewModel? _unit;

	public UnitViewModel? Unit
	{
		get => _unit;
		set
		{
			_unit = value;
			SelectedUnit = _unit;
		}
	}
	public UnitViewModel? SelectedUnit { get; set; }
}
