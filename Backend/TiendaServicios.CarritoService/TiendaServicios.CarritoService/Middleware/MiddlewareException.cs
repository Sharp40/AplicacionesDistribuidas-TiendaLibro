using TiendaServicios.CarritoService.Exceptions;
using ValidationException = TiendaServicios.CarritoService.Exceptions.ValidationException;

namespace TiendaServicios.CarritoService.Middleware;

public class MiddlewareException
{
    private readonly RequestDelegate _next;
    private readonly ILogger<MiddlewareException> _logger;

    public MiddlewareException(RequestDelegate next, ILogger<MiddlewareException> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Error de validación.",
                fields = ex.Errors
            });
        }
        catch (BusinessException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (NotFoundException ex)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado.");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Ocurrió un error inesperado. Inténtelo más tarde."
            });
        }
    }
}