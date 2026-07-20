using MediatR;
using Microsoft.AspNetCore.Mvc;
using TiendaApi.AutorService.Application;

namespace TiendaApi.AutorService.Controllers;


[ApiController]
[Route("api/Autores")]
public class AutorController : ControllerBase
{
    private readonly IMediator _mediator;

    public AutorController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<ActionResult<PaginadoResponse<AutorDto>>> GetAutores(
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanioPagina = 10,
    [FromQuery] string? nombre = null)
    {
        var request = new Consulta.ListaAutor
        {
            Pagina = pagina,
            TamanioPagina = tamanioPagina,
            Nombre = nombre
        };
        return await _mediator.Send(request);
    }


    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AutorDto>> GetAutor(Guid id)
    {
        var request = new ConsultaFiltro.AutorUnico { AutorGuid = id };
        return await _mediator.Send(request);
    }


    [HttpPost]
    public async Task<ActionResult<string>> CreateAutor(Nuevo.Ejecuta request)
    {
        var resultado = await _mediator.Send(request);
        return Ok(resultado);
    }
}
