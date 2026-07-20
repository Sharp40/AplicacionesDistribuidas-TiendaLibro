namespace TiendaApi.LibroService.Exceptions;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}