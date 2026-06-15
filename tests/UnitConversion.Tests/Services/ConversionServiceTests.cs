using Microsoft.Extensions.Logging;
using Moq;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;
using UnitConversion.Application.Services;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Domain.Constants;

namespace UnitConversion.Tests.Services;

public class ConversionServiceTests
{
    private readonly ConversionService _service;

    public ConversionServiceTests()
    {
        var repository =
            new InMemoryUnitDefinitionRepository();

        var converters = new List<IUnitConverter>
        {
            new LengthConverter(repository),
            new WeightConverter(repository),
            new TemperatureConverter()
        };

        var loggerMock =
            new Mock<ILogger<ConversionService>>();

        _service = new ConversionService(
            converters,
            repository,
            loggerMock.Object);
    }

    [Fact]
    public void Meter_To_Feet_Should_Return_Expected_Result()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = UnitNames.Meter,
            ToUnit = UnitNames.Feet
        };

        // Act
        var response = _service.Convert(request);

        // Assert
        Assert.Equal(
            328.084,
            response.ConvertedValue,
            precision: 3);
    }

    [Fact]
    public void Same_Unit_Should_Return_Same_Value()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 50,
            FromUnit = UnitNames.Meter,
            ToUnit = UnitNames.Meter
        };

        // Act
        var response = _service.Convert(request);

        // Assert
        Assert.Equal(
            50,
            response.ConvertedValue);
    }

    [Fact]
    public void Invalid_Unit_Should_Throw_InvalidUnitException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = "abc",
            ToUnit = UnitNames.Meter
        };

        // Act + Assert
        Assert.Throws<InvalidUnitException>(
            () => _service.Convert(request));
    }

    [Fact]
    public void Cross_Category_Conversion_Should_Throw_UnsupportedConversionException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            FromUnit = UnitNames.Meter,
            ToUnit = UnitNames.Kilogram
        };

        // Act + Assert
        Assert.Throws<UnsupportedConversionException>(
            () => _service.Convert(request));
    }

    [Fact]
    public void Celsius_To_Fahrenheit_Should_Return_32()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 0,
            FromUnit = UnitNames.Celsius,
            ToUnit = UnitNames.Fahrenheit
        };

        // Act
        var response = _service.Convert(request);

        // Assert
        Assert.Equal(
            32,
            response.ConvertedValue);
    }
}