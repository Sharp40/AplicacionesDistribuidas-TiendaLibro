using TiendaServicios.CarritoService.RemoteResponse;

namespace TiendaServicios.CarritoService.RemoteInterface;

public interface IAutorService
{
    Task<AutorRemoteResponse> GetAutor(Guid AutorId);
}
