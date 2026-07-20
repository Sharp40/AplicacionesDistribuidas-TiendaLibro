using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TiendaApi.LibroService.Persistence;

namespace TiendaApi.LibroService.Application;

public class ConsultaFiltro 
{
    public record LibroUnico : IRequest<LibroMaterialDto>
    {
        public Guid LibroId { get; set; }
    }


    public class Manejador : IRequestHandler<LibroUnico, LibroMaterialDto>
    {
        private readonly IMapper _mapper;
        private readonly ContextoLibreria _contexto;

        public Manejador(IMapper mapper, ContextoLibreria contexto)
        {
            _mapper = mapper;
            _contexto = contexto;
        }

        public async Task<LibroMaterialDto> Handle(LibroUnico request, CancellationToken cancellationToken)
        {
            var libro = await _contexto.LibreriaMaterial
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.LibreriaMaterialId == request.LibroId, cancellationToken);

            if (libro is null)
                throw new Exceptions.NotFoundException("Libro no encontrado.");

            return _mapper.Map<LibroMaterialDto>(libro);
        }
    }
}
