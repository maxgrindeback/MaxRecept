using MaxRecept.Application.ViewModels;

namespace MaxRecept.WebUI.Utilities;

public static class UnitConvert
{
	public static double ConvertBetweenUnits(double value, UnitViewModel unitFrom, UnitViewModel unitTo)
	{
		return (value * unitFrom.ConversionFactor) / unitTo.ConversionFactor;
	}

	public static double ConvertToStandard(double value, double factor)
	{
		return value * factor;
	}

	public static double ConvertFromStandard(double value, double factor)
	{
		return value / factor;
	}
}
