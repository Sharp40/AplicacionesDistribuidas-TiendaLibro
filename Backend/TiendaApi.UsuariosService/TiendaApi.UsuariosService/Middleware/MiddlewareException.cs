using TiendaApi.UsuariosService.Exceptions;
using ValidationException = TiendaApi.UsuariosService.Exceptions.ValidationException;

namespace TiendaApi.UsuariosService.Middleware;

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
            // 400 — errores de campos (FluentValidation)
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Error de validación.",
                fields = ex.Errors   // ej: { "Email": ["Email inválido."] }
            });
        }
        catch (BusinessException ex)
        {
            // 400 — regla de negocio (email duplicado, etc.)
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            // 401 — credenciales inválidas
            _logger.LogWarning(ex, "Acceso no autorizado.");
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            // 500 — cualquier error no controlado
            _logger.LogError(ex, "Error inesperado.");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "Ocurrió un error inesperado. Inténtelo más tarde."
            });
        }
    }
}