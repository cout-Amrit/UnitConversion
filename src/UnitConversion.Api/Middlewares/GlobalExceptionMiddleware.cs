using System.Net;
using System.Text.Json;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Application.DTOs;

namespace UnitConversion.Api.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidUnitException ex)
        {
            await HandleException(
                context,
                HttpStatusCode.BadRequest,
                ex.Message);
        }
        catch (UnsupportedConversionException ex)
        {
            await HandleException(
                context,
                HttpStatusCode.BadRequest,
                ex.Message);
        }
        catch (ArgumentException ex)
        {
            await HandleException(
                context,
                HttpStatusCode.BadRequest,
                ex.Message);
        }
        catch (Exception)
        {
            await HandleException(
                context,
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.");
        }
    }

    private static async Task HandleException(
        HttpContext context,
        HttpStatusCode statusCode,
        string message)
    {
        context.Response.StatusCode = (int)statusCode;

        context.Response.ContentType =
            "application/json";

        var response = new ErrorResponse
        {
            Message = message
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}