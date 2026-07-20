// Application/DescontarStockCommand.cs
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaApi.LibroService.Persistence;

namespace TiendaApi.LibroService.Application;

public class DescontarStockCommand
{
    public record Request(Guid LibroId, int Cantidad) : IRequest<Unit>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.");
        }
    }

    public class Handler : IRequestHandler<Request, Unit>
    {
        private readonly ContextoLibreria _contexto;

        public Handler(ContextoLibreria contexto)
        {
            _contexto = contexto;
        }

        public async Task<Unit> Handle(Request request, CancellationToken cancellationToken)
        {
            var libro = await _contexto.LibreriaMaterial
                .FirstOrDefaultAsync(l => l.LibreriaMaterialId == request.LibroId, cancellationToken);

            if (libro is null)
                throw new Exceptions.NotFoundException("Libro no encontrado.");

            if (libro.Stock < request.Cantidad)
                throw new Exceptions.BusinessException(
                    $"Stock insuficiente. Disponible: {libro.Stock}, solicitado: {request.Cantidad}.");

            libro.Stock -= request.Cantidad;

            bool resultado = await _contexto.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo actualizar el stock.");

            return Unit.Value;
        }
    }
}