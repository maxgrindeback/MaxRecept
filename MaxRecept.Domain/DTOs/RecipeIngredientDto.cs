namespace MaxRecept.Domain.DTOs;

public abstract class RecipeIngredientDto
{
    public int Id { get; set; }

    public int SortOrder { get; set; }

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

	private UnitDto? _unit;

	public UnitDto? Unit
	{
		get => _unit;
		set
		{
			_unit = value;
			SelectedUnit = _unit;
		}
	}
	public UnitDto? SelectedUnit { get; set; }
}