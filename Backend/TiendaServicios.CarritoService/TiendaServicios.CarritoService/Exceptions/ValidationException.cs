namespace TiendaServicios.CarritoService.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("Uno o más errores de validación ocurrieron.")
    {
        Errors = errors;
    }
}