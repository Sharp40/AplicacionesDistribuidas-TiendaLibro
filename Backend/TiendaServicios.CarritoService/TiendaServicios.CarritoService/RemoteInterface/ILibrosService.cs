using TiendaServicios.CarritoService.RemoteModel;

namespace TiendaServicios.CarritoService.RemoteInterface;

public interface ILibrosService
{
    Task<(bool resultado, LibroRemote Libro, string ErrorMessage)> GetLibro(Guid LibroId);

    Task<(bool resultado, string ErrorMessage)> DescontarStock(Guid LibroId, int Cantidad);
}
