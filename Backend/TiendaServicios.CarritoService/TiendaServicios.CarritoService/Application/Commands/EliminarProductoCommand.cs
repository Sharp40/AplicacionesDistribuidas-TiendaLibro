using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Persistence;

namespace TiendaServicios.CarritoService.Application.Commands;

public class EliminarProductoCommand
{
    public record Request(Guid UsuarioId, Guid ProductoId) : IRequest<Unit>;

    public class Handler : IRequestHandler<Request, Unit>
    {
        private readonly CarritoContexto _contexto;

        public Handler(CarritoContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<Unit> Handle(Request request, CancellationToken cancellationToken)
        {
            var carrito = await _contexto.CarritoSesion
                .Include(c => c.ListaDetalle)
                .FirstOrDefaultAsync(c => c.UsuarioId == request.UsuarioId
                    && c.Activo, cancellationToken);

            if (carrito is null)
                throw new Exceptions.NotFoundException("Carrito no encontrado.");

            var detalle = carrito.ListaDetalle
                .FirstOrDefault(d => d.ProductoSeleccionado == request.ProductoId);

            if (detalle is null)
                throw new Exceptions.NotFoundException("Producto no encontrado en el carrito.");

            _contexto.CarritoSesionDetalle.Remove(detalle);

            bool resultado = await _contexto.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo eliminar el producto.");

            return Unit.Value;
        }
    }
}
