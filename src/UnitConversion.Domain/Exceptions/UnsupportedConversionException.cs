namespace UnitConversion.Domain.Exceptions;

public class UnsupportedConversionException : Exception
{
    public UnsupportedConversionException(string from, string to)
        : base($"Conversion from '{from}' to '{to}' is not possible.")
    {
    }
}