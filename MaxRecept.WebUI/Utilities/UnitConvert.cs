using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Utilities;

public static class UnitConvert
{
	public static double ConvertBetweenUnits(double value, UnitDto unitFrom, UnitDto unitTo)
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
