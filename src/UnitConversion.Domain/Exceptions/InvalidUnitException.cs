namespace UnitConversion.Domain.Exceptions;

public class InvalidUnitException : Exception
{
    public InvalidUnitException(string unit)
        : base($"Unit '{unit}' is not supported.")
    {
    }
}