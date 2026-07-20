using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Persistence;
using TiendaServicios.CarritoService.RemoteInterface;

namespace TiendaServicios.CarritoService.Application.Commands;

public class ActualizarCantidadCommand
{
    public record Request(Guid UsuarioId, Guid ProductoId, int Cantidad) : IRequest<Unit>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.")
                .LessThanOrEqualTo(10).WithMessage("No puedes tener más de 10 unidades por producto.");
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

            // Verificar stock
            var respuestaLibro = await _librosService.GetLibro(request.ProductoId);

            if (!respuestaLibro.resultado)
                throw new Exceptions.NotFoundException("El libro no fue encontrado.");

            if (respuestaLibro.Libro.Stock < request.Cantidad)
                throw new Exceptions.BusinessException(
                    $"Stock insuficiente. Disponible: {respuestaLibro.Libro.Stock}.");

            detalle.Cantidad = request.Cantidad;

            bool resultado = await _contexto.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo actualizar la cantidad.");

            return Unit.Value;
        }
    }
}