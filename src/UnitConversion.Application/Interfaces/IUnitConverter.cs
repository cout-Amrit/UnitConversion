using UnitConversion.Domain.Enums;

namespace UnitConversion.Application.Interfaces;

public interface IUnitConverter
{
    ConversionCategory Category { get; }

    double Convert(
        double value,
        string fromUnit,
        string toUnit);
}