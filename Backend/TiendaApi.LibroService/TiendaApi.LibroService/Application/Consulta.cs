using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaApi.LibroService.Application.DTOs;
using TiendaApi.LibroService.Persistence;

namespace TiendaApi.LibroService.Application;

public class Consulta
{
    public record Ejecuta : IRequest<PaginadoResponse<LibroMaterialDto>>
    {
        public int Pagina { get; init; } = 1;
        public int TamanioPagina { get; init; } = 10;
        public string? Titulo { get; init; }
    }

    public class EjecutaValidacion : AbstractValidator<Ejecuta>
    {
        public EjecutaValidacion()
        {
            RuleFor(x => x.Pagina)
                .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor a 0.");
            RuleFor(x => x.TamanioPagina)
                .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
        }
    }

    public class Manejador : IRequestHandler<Ejecuta, PaginadoResponse<LibroMaterialDto>>
    {
        private readonly ContextoLibreria _contexto;
        private readonly IMapper _mapper;

        public Manejador(ContextoLibreria contexto, IMapper mapper)
        {
            _contexto = contexto;
            _mapper = mapper;
        }

        public async Task<PaginadoResponse<LibroMaterialDto>> Handle(Ejecuta request, CancellationToken ct)
        {
            var query = _contexto.LibreriaMaterial.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Titulo))
                query = query.Where(l => l.Titulo!.ToLower().Contains(request.Titulo.ToLower()));

            int total = await query.CountAsync(ct);

            var libros = await query
                .OrderBy(l => l.Titulo)
                .Skip((request.Pagina - 1) * request.TamanioPagina)
                .Take(request.TamanioPagina)
                .ToListAsync(ct);

            return new PaginadoResponse<LibroMaterialDto>(
                Data: _mapper.Map<List<LibroMaterialDto>>(libros),
                Pagina: request.Pagina,
                TamanioPagina: request.TamanioPagina,
                TotalRegistros: total,
                TotalPaginas: (int)Math.Ceiling(total / (double)request.TamanioPagina)
            );
        }
    }
}