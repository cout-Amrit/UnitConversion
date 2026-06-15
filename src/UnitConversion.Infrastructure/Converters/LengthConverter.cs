using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Infrastructure.Converters;

public class LengthConverter : IUnitConverter
{
    private readonly IUnitDefinitionRepository _repository;

    public LengthConverter(IUnitDefinitionRepository repository)
    {
        _repository = repository;
    }

    public ConversionCategory Category => ConversionCategory.Length;

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        var from = _repository.GetUnit(fromUnit);
        var to = _repository.GetUnit(toUnit);

        double valueInMeters = value * from.Factor;

        return valueInMeters / to.Factor;
    }
}