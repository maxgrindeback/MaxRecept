namespace MaxRecept.Domain.Models;

public abstract class RecipeIngredient
{
    public int Id { get; set; }


	//public double Quantity { get; set; }
	private double _quantity;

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


	//public Unit? Unit { get; set; }

	private Unit? _unit;

	public Unit? Unit
	{
		get => _unit;
		set
		{
			_unit = value;
			SelectedUnit = _unit;
		}
	}
	public Unit? SelectedUnit { get; set; }
}