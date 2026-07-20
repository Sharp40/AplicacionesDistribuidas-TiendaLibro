using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaApi.AutorService.Persistence;

namespace TiendaApi.AutorService.Application;

public class Consulta
{
    public record ListaAutor : IRequest<PaginadoResponse<AutorDto>>
    {
        public int Pagina { get; init; } = 1;
        public int TamanioPagina { get; init; } = 10;
        public string? Nombre { get; init; } 
    }

    public class Manejador : IRequestHandler<ListaAutor, PaginadoResponse<AutorDto>>
    {
        private readonly IMapper _mapper;
        private readonly ContextoAutor _context;

        public Manejador(IMapper mapper, ContextoAutor context)
        {
            _mapper = mapper;
            _context = context;
        }


        public class ListaAutorValidacion : AbstractValidator<ListaAutor>
        {
            public ListaAutorValidacion()
            {
                RuleFor(x => x.Pagina)
                    .GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor a 0.");
                RuleFor(x => x.TamanioPagina)
                    .InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
            }
        }

        public async Task<PaginadoResponse<AutorDto>> Handle(ListaAutor request, CancellationToken ct)
        {
            var query = _context.AutorLibro.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Nombre))
                query = query.Where(a =>
                    a.Nombre.ToLower().Contains(request.Nombre.ToLower()) ||
                    a.Apellido.ToLower().Contains(request.Nombre.ToLower()));


            int total = await query.CountAsync(ct);

            var autores = await query
                .OrderBy(a => a.Apellido).ThenBy(a => a.Nombre)
                .Skip((request.Pagina - 1) * request.TamanioPagina)
                .Take(request.TamanioPagina)
                .ToListAsync(ct);

            return new PaginadoResponse<AutorDto>(
                Data: _mapper.Map<List<AutorDto>>(autores),
                Pagina: request.Pagina,
                TamanioPagina: request.TamanioPagina,
                TotalRegistros: total,
                TotalPaginas: (int)Math.Ceiling(total / (double)request.TamanioPagina)
            );
        }
    }
}
