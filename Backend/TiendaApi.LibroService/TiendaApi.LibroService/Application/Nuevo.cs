using FluentValidation;
using MediatR;
using TiendaApi.LibroService.Models;
using TiendaApi.LibroService.Persistence;

namespace TiendaApi.LibroService.Application;

public class Nuevo
{
    public record Ejecuta : IRequest<string>
    {
        public string? Titulo { get; set; }
        public DateOnly? FechaPublicacion { get; set; }
        public decimal Precio { get; set; }

        public int Stock { get; set; }
        public Guid? AutorLibro { get; set; }
    }

    public class EjecutaValidacion : AbstractValidator<Ejecuta>
    {
        public EjecutaValidacion()
        {
            RuleFor(x => x.Titulo)
                .NotEmpty().WithMessage("El título es requerido.")
                .MaximumLength(200).WithMessage("El título no puede superar 200 caracteres.");

            RuleFor(x => x.FechaPublicacion)
                .NotEmpty().WithMessage("La fecha de publicación es requerida.");

            RuleFor(x => x.AutorLibro)
                .NotEmpty().WithMessage("El autor es requerido.");

            RuleFor(x => x.Precio)
                .GreaterThan(0).WithMessage("El precio debe ser mayor a 0.");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");
        }
    }


    public class Manejador: IRequestHandler<Ejecuta, string>
    {
        private readonly ContextoLibreria _contexto;

        public Manejador(ContextoLibreria contexto)
        {
            _contexto = contexto;
        }

        public async Task<string> Handle(Ejecuta request, CancellationToken cancellationToken)
        {
            var libro = new LibreriaMaterial
            {
                LibreriaMaterialId = Guid.NewGuid(),
                Titulo = request.Titulo,
                FechaPublicacion = request.FechaPublicacion,
                AutorLibro = request.AutorLibro,
                Precio = request.Precio,
                Stock = request.Stock
            };

            _contexto.LibreriaMaterial.Add(libro);

            bool resultado = await _contexto.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo crear el libro.");

            return "Libro creado exitosamente.";
        }
    }
}