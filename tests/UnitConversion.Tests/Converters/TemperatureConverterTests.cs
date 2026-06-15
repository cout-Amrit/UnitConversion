using UnitConversion.Infrastructure.Converters;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Tests.Converters;

public class TemperatureConverterTests
{
    private readonly TemperatureConverter _converter = new();

    [Fact]
    public void Celsius_To_Fahrenheit()
    {
        var result =
            _converter.Convert(
                0,
                UnitNames.Celsius,
                UnitNames.Fahrenheit);

        Assert.Equal(32, result);
    }

    [Fact]
    public void Fahrenheit_To_Celsius()
    {
        var result =
            _converter.Convert(
                32,
                UnitNames.Fahrenheit,
                UnitNames.Celsius);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Kelvin_To_Fahrenheit()
    {
        var result =
            _converter.Convert(
                273.15,
                UnitNames.Kelvin,
                UnitNames.Fahrenheit);

        Assert.Equal(
            32,
            result,
            precision: 4);
    }
}