using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;

namespace UnitConversion.Api.Controllers;


/// <summary>
/// Provides endpoints for unit conversions.
/// </summary>
[ApiController]
[Route("api/v1/conversions")]
public class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;

    public ConversionsController(
        IConversionService conversionService)
    {
        _conversionService = conversionService;
    }
    
    /// <summary>
    /// Converts a numeric value between units.
    /// </summary>
    ///
    /// <remarks>
    /// Supported categories:
    ///
    /// Length:
    /// meter, kilometer, centimeter, feet, inch
    ///
    /// Weight:
    /// kilogram, gram, pound
    ///
    /// Temperature:
    /// celsius, fahrenheit, kelvin
    ///
    /// Example:
    ///
    ///     POST /api/v1/conversions
    ///
    ///     {
    ///       "value":100,
    ///       "fromUnit":"meter",
    ///       "toUnit":"feet"
    ///     }
    ///
    /// </remarks>
    ///
    /// <response code="200">
    /// Conversion successful.
    /// </response>
    ///
    /// <response code="400">
    /// Invalid unit or unsupported conversion.
    /// </response>
    [HttpPost]
    [ProducesResponseType(
        typeof(ConversionResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ErrorResponse),
        StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResponse> Convert(
    [FromBody] ConversionRequest request)
    {
        var response =
            _conversionService.Convert(request);

        return Ok(response);
    }
}