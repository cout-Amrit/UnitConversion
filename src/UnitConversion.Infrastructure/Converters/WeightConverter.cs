using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Infrastructure.Converters;

public class WeightConverter : IUnitConverter
{
    private readonly IUnitDefinitionRepository _repository;

    public WeightConverter(
        IUnitDefinitionRepository repository)
    {
        _repository = repository;
    }

    public ConversionCategory Category => ConversionCategory.Weight;

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        var from = _repository.GetUnit(fromUnit);
        var to = _repository.GetUnit(toUnit);

        double valueInKg = value * from.Factor;

        return valueInKg / to.Factor;
    }
}