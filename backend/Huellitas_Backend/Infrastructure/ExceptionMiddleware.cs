using System.Text.Json;
using Huellitas_Backend.Logica.Exceptions;

namespace Huellitas_Backend.Infrastructure;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            await Responder(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (BadRequestException ex)
        {
            await Responder(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await Responder(context, StatusCodes.Status500InternalServerError,
                "Ocurrió un error interno en el servidor.");
        }
    }

    private static async Task Responder(HttpContext context, int status, string mensaje)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";
        var cuerpo = JsonSerializer.Serialize(new { status, mensaje });
        await context.Response.WriteAsync(cuerpo);
    }
}