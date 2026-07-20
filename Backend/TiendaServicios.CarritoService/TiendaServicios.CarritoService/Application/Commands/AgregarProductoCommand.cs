using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Models;
using TiendaServicios.CarritoService.Persistence;
using TiendaServicios.CarritoService.RemoteInterface;

namespace TiendaServicios.CarritoService.Application.Commands;

public class AgregarProductoCommand
{
    public record Request(Guid UsuarioId, Guid ProductoId, int Cantidad) : IRequest<Unit>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.ProductoId)
                .NotEmpty().WithMessage("El producto es requerido.");

            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.")
                .LessThanOrEqualTo(10).WithMessage("No puedes agregar más de 10 unidades por producto.");
        }
    }

    public class Handler : IRequestHandler<Request, Unit>
    {
        private readonly CarritoContexto _contexto;
        private readonly ILibrosService _librosService;

        public Handler(CarritoContexto contexto, ILibrosService librosService)
        {
            _contexto = contexto;
            _librosService = librosService;
        }

        public async Task<Unit> Handle(Request request, CancellationToken cancellationToken)
        {
            // Verificar que el libro existe y tiene stock
            var respuestaLibro = await _librosService.GetLibro(request.ProductoId);

            if (!respuestaLibro.resultado)
                throw new Exceptions.NotFoundException("El libro no fue encontrado.");

            if (respuestaLibro.Libro.Stock < request.Cantidad)
                throw new Exceptions.BusinessException(
                    $"Stock insuficiente. Disponible: {respuestaLibro.Libro.Stock}.");

            // Buscar carrito activo del usuario
            var carrito = await _contexto.CarritoSesion
                .Include(c => c.ListaDetalle)
                .FirstOrDefaultAsync(c => c.UsuarioId == request.UsuarioId
                    && c.Activo, cancellationToken);

            // Si no tiene carrito activo, crear uno
            if (carrito is null)
            {
                carrito = new CarritoSesion
                {
                    UsuarioId = request.UsuarioId,
                    FechaCreacion = DateTime.UtcNow,
                    Activo = true
                };
                _contexto.CarritoSesion.Add(carrito);
                await _contexto.SaveChangesAsync(cancellationToken);
            }

            // Si el producto ya está en el carrito, sumar cantidad
            var detalleExistente = carrito.ListaDetalle
                .FirstOrDefault(d => d.ProductoSeleccionado == request.ProductoId);

            if (detalleExistente is not null)
            {
                int nuevaCantidad = detalleExistente.Cantidad + request.Cantidad;

                if (nuevaCantidad > respuestaLibro.Libro.Stock)
                    throw new Exceptions.BusinessException(
                        $"Stock insuficiente. Disponible: {respuestaLibro.Libro.Stock}, " +
                        $"ya tienes {detalleExistente.Cantidad} en el carrito.");

                detalleExistente.Cantidad = nuevaCantidad;
            }
            else
            {
                carrito.ListaDetalle.Add(new CarritoSesionDetalle
                {
                    ProductoSeleccionado = request.ProductoId,
                    Cantidad = request.Cantidad,
                    FechaCreacion = DateTime.UtcNow,
                    CarritoSesionId = carrito.CarritoSesionId
                });
            }

            bool resultado = await _contexto.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo agregar el producto al carrito.");

            return Unit.Value;
        }
    }
}
