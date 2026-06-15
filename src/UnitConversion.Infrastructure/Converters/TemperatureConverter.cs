using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Infrastructure.Converters;

public class TemperatureConverter : IUnitConverter
{
    public ConversionCategory Category =>
        ConversionCategory.Temperature;

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        // Convert source to Celsius
        double celsius = ToCelsius(value, fromUnit);

        // Convert Celsius to target unit
        return FromCelsius(celsius, toUnit);
    }

    private static double ToCelsius(
        double value,
        string unit)
    {
        return unit.ToLowerInvariant() switch
        {
            UnitNames.Celsius => value,

            UnitNames.Fahrenheit => (value - 32) * 5.0 / 9.0,

            UnitNames.Kelvin => value - 273.15,

            _ => throw new InvalidOperationException(
                $"Unsupported temperature unit '{unit}'")
        };
    }

    private static double FromCelsius(
        double value,
        string unit)
    {
        return unit.ToLowerInvariant() switch
        {
            UnitNames.Celsius => value,

            UnitNames.Fahrenheit => (value * 9.0 / 5.0) + 32,

            UnitNames.Kelvin => value + 273.15,

            _ => throw new InvalidOperationException(
                $"Unsupported temperature unit '{unit}'")
        };
    }
}