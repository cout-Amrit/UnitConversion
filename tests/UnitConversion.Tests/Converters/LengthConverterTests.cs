using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Tests.Converters;

public class LengthConverterTests
{
    private readonly LengthConverter _converter;

    public LengthConverterTests()
    {
        _converter =
            new LengthConverter(
                new InMemoryUnitDefinitionRepository());
    }

    [Fact]
    public void Meter_To_Feet()
    {
        var result =
            _converter.Convert(
                100,
                UnitNames.Meter,
                UnitNames.Feet);

        Assert.Equal(
            328.084,
            result,
            precision: 3);
    }

    [Fact]
    public void Kilometer_To_Meter()
    {
        var result =
            _converter.Convert(
                1,
                UnitNames.Kilometer,
                UnitNames.Meter);

        Assert.Equal(
            1000,
            result);
    }
}