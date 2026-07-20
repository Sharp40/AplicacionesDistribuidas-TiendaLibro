namespace TiendaApi.UsuariosService.Exceptions;

public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}
