using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Entities;

public class UnitDefinition
{
    public required string Name { get; set; }

    public required ConversionCategory Category { get; set; }

    public double Factor { get; set; }
}