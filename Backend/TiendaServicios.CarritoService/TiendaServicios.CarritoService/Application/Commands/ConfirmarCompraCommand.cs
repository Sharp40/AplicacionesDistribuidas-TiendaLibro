using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Application.DTOs;
using TiendaServicios.CarritoService.Persistence;
using TiendaServicios.CarritoService.RemoteInterface;

namespace TiendaServicios.CarritoService.Application.Commands;

public class ConfirmarCompraCommand
{
    public record Request(Guid UsuarioId) : IRequest<ConfirmarCompraResponse>;

    public class Handler : IRequestHandler<Request, ConfirmarCompraResponse>
    {
        private readonly CarritoContexto _contexto;
        private readonly ILibrosService _librosService;

        public Handler(CarritoContexto contexto, ILibrosService librosService)
        {
            _contexto = contexto;
            _librosService = librosService;
        }

        public async Task<ConfirmarCompraResponse> Handle(Request request, CancellationToken cancellationToken)
        {
            var carrito = await _contexto.CarritoSesion
                .Include(c => c.ListaDetalle)
                .FirstOrDefaultAsync(c => c.UsuarioId == request.UsuarioId
                    && c.Activo, cancellationToken);

            if (carrito is null)
                throw new Exceptions.NotFoundException("No tienes un carrito activo.");

            if (!carrito.ListaDetalle.Any())
                throw new Exceptions.BusinessException("El carrito está vacío.");

            // Validar stock de todos antes de descontar ninguno
            foreach (var detalle in carrito.ListaDetalle)
            {
                var respuestaLibro = await _librosService.GetLibro(detalle.ProductoSeleccionado);

                if (!respuestaLibro.resultado)
                    throw new Exceptions.BusinessException(
                        $"El libro {detalle.ProductoSeleccionado} ya no está disponible.");

                if (respuestaLibro.Libro.Stock < detalle.Cantidad)
                    throw new Exceptions.BusinessException(
                        $"Stock insuficiente para '{respuestaLibro.Libro.Titulo}'. " +
                        $"Disponible: {respuestaLibro.Libro.Stock}, solicitado: {detalle.Cantidad}.");
            }

            //  Si todo está bien, descontar
            foreach (var detalle in carrito.ListaDetalle)
            {
                var descuento = await _librosService
                    .DescontarStock(detalle.ProductoSeleccionado, detalle.Cantidad);

                if (!descuento.resultado)
                    throw new Exceptions.BusinessException(
                        $"No se pudo procesar el stock: {descuento.ErrorMessage}");
            }

            carrito.Activo = false;
            await _contexto.SaveChangesAsync(cancellationToken);

            return new ConfirmarCompraResponse(
                OrdenId: Guid.NewGuid(),
                FechaCompra: DateTime.UtcNow,
                TotalProductos: carrito.ListaDetalle.Sum(d => d.Cantidad)
            );
        }
    }
}