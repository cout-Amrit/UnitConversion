using UnitConversion.Application.DTOs;

namespace UnitConversion.Application.Validators;

public static class ConversionRequestValidator
{
    public static void Validate(
        ConversionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FromUnit))
        {
            throw new ArgumentException(
                "FromUnit is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ToUnit))
        {
            throw new ArgumentException(
                "ToUnit is required.");
        }
    }
}