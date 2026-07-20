namespace TiendaApi.AutorService.Exceptions;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}