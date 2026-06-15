using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Tests.Converters;

public class WeightConverterTests
{
    private readonly WeightConverter _converter;

    public WeightConverterTests()
    {
        _converter =
            new WeightConverter(
                new InMemoryUnitDefinitionRepository());
    }

    [Fact]
    public void Kilogram_To_Pound()
    {
        var result =
            _converter.Convert(
                1,
                UnitNames.Kilogram,
                UnitNames.Pound);

        Assert.Equal(
            2.2046,
            result,
            precision: 4);
    }

    [Fact]
    public void Gram_To_Kilogram()
    {
        var result =
            _converter.Convert(
                500,
                UnitNames.Gram,
                UnitNames.Kilogram);

        Assert.Equal(
            0.5,
            result);
    }
}