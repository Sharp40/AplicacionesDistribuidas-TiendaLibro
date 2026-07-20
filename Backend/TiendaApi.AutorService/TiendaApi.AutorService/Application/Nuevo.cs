using FluentValidation;
using MediatR;
using System.Globalization;
using TiendaApi.AutorService.Models;
using TiendaApi.AutorService.Persistence;

namespace TiendaApi.AutorService.Application;

public class Nuevo
{
    public record Ejecuta : IRequest<string>
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
    }


    public class  EjecutaValidacion : AbstractValidator<Ejecuta>
    {
        public EjecutaValidacion()
        {
            RuleFor(a => a.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .MaximumLength(255).WithMessage("El nombre no puede superar 255 caracteres.");

            RuleFor(a => a.Apellido)
                .NotEmpty().WithMessage("El apellido es requerido.")
                .MaximumLength(255).WithMessage("El apellido no puede superar 255 caracteres.");

            RuleFor(a => a.FechaNacimiento)
                .NotEmpty().WithMessage("La fecha de nacimiento es requerida.")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La fecha de nacimiento no puede ser una fecha futura.")
                .Must(BeAValidDate).WithMessage("La fecha debe tener el formato dd/MM/yyyy y ser válida.");
        }
        private bool BeAValidDate(DateOnly? fecha)
        {
            if (!fecha.HasValue) return false;

            return DateOnly.TryParseExact(fecha.Value.ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }
    }



    public class Manejador : IRequestHandler<Ejecuta, string>
    {
        private readonly ContextoAutor _context;

        public Manejador(ContextoAutor context)
        {
            _context = context;
        }

        // Application/Nuevo.cs
        public async Task<string> Handle(Ejecuta request, CancellationToken cancellationToken)
        {
            var autor = new AutorLibro
            {
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                FechaNacimiento = request.FechaNacimiento,
                AutorLibroGuid = Guid.NewGuid()
            };

            _context.AutorLibro.Add(autor);

            bool resultado = await _context.SaveChangesAsync(cancellationToken) > 0;

            if (!resultado)
                throw new Exceptions.BusinessException("No se pudo crear el autor.");

            return "Registro creado exitosamente.";
        }
    }

}
