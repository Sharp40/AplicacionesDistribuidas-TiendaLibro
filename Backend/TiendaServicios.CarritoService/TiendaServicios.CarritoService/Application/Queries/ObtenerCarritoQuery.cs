using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Application.DTOs;
using TiendaServicios.CarritoService.Persistence;
using TiendaServicios.CarritoService.RemoteInterface;
using TiendaServicios.CarritoService.RemoteModel;

namespace TiendaServicios.CarritoService.Application.Queries;

public class ObtenerCarritoQuery
{
    public record Request(Guid UsuarioId) : IRequest<CarritoSesionResponse>;

    public class Handler : IRequestHandler<Request, CarritoSesionResponse>
    {
        private readonly CarritoContexto _contexto;
        private readonly ILibrosService _librosService;
        private readonly IAutorService _autorService;

        public Handler(
            CarritoContexto contexto,
            ILibrosService librosService,
            IAutorService autorService)
        {
            _contexto = contexto;
            _librosService = librosService;
            _autorService = autorService;
        }

        public async Task<CarritoSesionResponse> Handle(
    Request request, CancellationToken cancellationToken)
        {
            var carrito = await _contexto.CarritoSesion
                .AsNoTracking()
                .Include(c => c.ListaDetalle)
                .FirstOrDefaultAsync(c => c.UsuarioId == request.UsuarioId
                    && c.Activo, cancellationToken);

            if (carrito is null)
                return new CarritoSesionResponse
                {
                    CarritoId = 0,
                    FechaCreacionSesion = null,
                    ListaProductos = new(),
                    ServicioLibrosDisponible = true,
                    ServicioAutoresDisponible = true
                };

            var tareas = carrito.ListaDetalle.Select(async detalle =>
            {
                var respuestaLibro = await _librosService.GetLibro(detalle.ProductoSeleccionado);

                if (!respuestaLibro.resultado)
                    return (Item: (CarritoDetalleSesionResponse?)null,
                            LibroOk: false,
                            AutorOk: true);

                var autorId = respuestaLibro.Libro.AutorLibro ?? Guid.Empty;
                var respuestaAutor = await _autorService.GetAutor(autorId);

                var item = new CarritoDetalleSesionResponse
                {
                    LibroId = respuestaLibro.Libro.LibreriaMaterialId,
                    TituloLibro = respuestaLibro.Libro.Titulo,
                    FechaPublicacion = respuestaLibro.Libro.FechaPublicacion,
                    Precio = respuestaLibro.Libro.Precio,
                    Cantidad = detalle.Cantidad,
                    Subtotal = respuestaLibro.Libro.Precio * detalle.Cantidad,
                    Autor = respuestaAutor.Autor is not null
                        ? new GetAutorRemote
                        {
                            Nombre = respuestaAutor.Autor.Nombre,
                            Apellido = respuestaAutor.Autor.Apellido,
                            AutorLibroGuid = respuestaAutor.Autor.AutorLibroGuid,
                            FechaNacimiento = respuestaAutor.Autor.FechaNacimiento
                        }
                        : null
                };

                return (Item: (CarritoDetalleSesionResponse?)item,
                        LibroOk: true,
                        AutorOk: respuestaAutor.Resultado);
            });

            var resultados = await Task.WhenAll(tareas);

            // Leer flags de los resultados — thread-safe
            var lista = resultados
                .Where(r => r.Item is not null)
                .Select(r => r.Item!)
                .ToList();

            return new CarritoSesionResponse
            {
                CarritoId = carrito.CarritoSesionId,
                FechaCreacionSesion = carrito.FechaCreacion,
                ListaProductos = lista,
                Total = lista.Sum(p => p.Subtotal),
                ServicioLibrosDisponible = resultados.All(r => r.LibroOk),
                ServicioAutoresDisponible = resultados.All(r => r.AutorOk)
            };
        }
    }
}