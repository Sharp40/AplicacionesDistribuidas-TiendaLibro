using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaApi.AutorService.Persistence;

namespace TiendaApi.AutorService.Application;

public class ConsultaFiltro
{
    public record AutorUnico : IRequest<AutorDto>
    {
        public Guid AutorGuid { get; set; }
    }


    public class Manejador : IRequestHandler<AutorUnico, AutorDto>
    {
        private readonly ContextoAutor _context;
        private readonly IMapper _mapper;

        public Manejador(ContextoAutor context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AutorDto> Handle(AutorUnico request, CancellationToken cancellationToken)
        {
            var autor = await _context.AutorLibro
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.AutorLibroGuid == request.AutorGuid, cancellationToken);

            if (autor is null)
                throw new Exceptions.BusinessException("Autor no encontrado.");

            return _mapper.Map<AutorDto>(autor);
        }
    }

}
