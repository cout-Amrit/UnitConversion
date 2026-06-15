using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;
using UnitConversion.Application.Validators;
using UnitConversion.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace UnitConversion.Application.Services;

public class ConversionService : IConversionService
{
    private readonly IEnumerable<IUnitConverter> _converters;
    private readonly IUnitDefinitionRepository _repository;

    private readonly ILogger<ConversionService> _logger;

    public ConversionService(
        IEnumerable<IUnitConverter> converters,
        IUnitDefinitionRepository repository,
        ILogger<ConversionService> logger)
    {
        _converters = converters;
        _repository = repository;
        _logger = logger;
    }

    public ConversionResponse Convert(
        ConversionRequest request)
    {
        _logger.LogInformation(
            "Converting {Value} from {FromUnit} to {ToUnit}",
            request.Value,
            request.FromUnit,
            request.ToUnit);

        ConversionRequestValidator.Validate(request);

        var from = _repository.GetUnit(request.FromUnit);
        var to = _repository.GetUnit(request.ToUnit);

        if (from.Category != to.Category)
        {
            throw new UnsupportedConversionException(
                request.FromUnit,
                request.ToUnit);
        }

        var converter = _converters
            .First(c => c.Category == from.Category);

        double convertedValue =
            converter.Convert(
                request.Value,
                request.FromUnit,
                request.ToUnit);

        return new ConversionResponse
        {
            OriginalValue = request.Value,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            ConvertedValue = Math.Round(convertedValue, 4)
        };
    }
}