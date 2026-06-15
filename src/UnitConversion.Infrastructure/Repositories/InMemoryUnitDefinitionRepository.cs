using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Infrastructure.Repositories;

public class InMemoryUnitDefinitionRepository : IUnitDefinitionRepository
{
    private readonly Dictionary<string, UnitDefinition> _units =
        new(StringComparer.OrdinalIgnoreCase)
        {
            // Length
            [UnitNames.Meter] = new()
            {
                Name = UnitNames.Meter,
                Category = ConversionCategory.Length,
                Factor = 1
            },

            [UnitNames.Kilometer] = new()
            {
                Name = UnitNames.Kilometer,
                Category = ConversionCategory.Length,
                Factor = 1000
            },

            [UnitNames.Centimeter] = new()
            {
                Name = UnitNames.Centimeter,
                Category = ConversionCategory.Length,
                Factor = 0.01
            },

            [UnitNames.Feet] = new()
            {
                Name = UnitNames.Feet,
                Category = ConversionCategory.Length,
                Factor = 0.3048
            },

            [UnitNames.Inch] = new()
            {
                Name = UnitNames.Inch,
                Category = ConversionCategory.Length,
                Factor = 0.0254
            },

            // Weight
            [UnitNames.Kilogram] = new()
            {
                Name = UnitNames.Kilogram,
                Category = ConversionCategory.Weight,
                Factor = 1
            },

            [UnitNames.Gram] = new()
            {
                Name = UnitNames.Gram,
                Category = ConversionCategory.Weight,
                Factor = 0.001
            },

            [UnitNames.Pound] = new()
            {
                Name = UnitNames.Pound,
                Category = ConversionCategory.Weight,
                Factor = 0.453592
            },

            // Temperature
            [UnitNames.Celsius] = new()
            {
                Name = UnitNames.Celsius,
                Category = ConversionCategory.Temperature,
                Factor = 1
            },

            [UnitNames.Fahrenheit] = new()
            {
                Name = UnitNames.Fahrenheit,
                Category = ConversionCategory.Temperature,
                Factor = 1
            },

            [UnitNames.Kelvin] = new()
            {
                Name = UnitNames.Kelvin,
                Category = ConversionCategory.Temperature,
                Factor = 1
            }
        };

    public UnitDefinition GetUnit(string unitName)
    {
        if (!_units.TryGetValue(unitName, out var unit))
        {
            throw new InvalidUnitException(unitName);
        }

        return unit;
    }

    public bool UnitExists(string unitName)
    {
        return _units.ContainsKey(unitName);
    }
}