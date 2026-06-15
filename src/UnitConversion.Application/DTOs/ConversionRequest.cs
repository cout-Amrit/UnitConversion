namespace UnitConversion.Application.DTOs;

public class ConversionRequest
{
    public double Value { get; set; }

    public required string FromUnit { get; set; }

    public required string ToUnit { get; set; }
}