// Controllers/LibroController.cs
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TiendaApi.LibroService.Application;
using TiendaApi.LibroService.Application.DTOs;

namespace TiendaApi.LibroService.Controllers;

[ApiController]
[Route("api/libroMaterial")]
public class LibroController : ControllerBase 
{
    private readonly IMediator _mediator;

    public LibroController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginadoResponse<LibroMaterialDto>>> Get(
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanioPagina = 10,
    [FromQuery] string? titulo = null)
    {
        return await _mediator.Send(new Consulta.Ejecuta
        {
            Pagina = pagina,
            TamanioPagina = tamanioPagina,
            Titulo = titulo
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LibroMaterialDto>> Get(Guid id)
    {
        return await _mediator.Send(new ConsultaFiltro.LibroUnico { LibroId = id });
    }

    [HttpPost]
    public async Task<ActionResult<string>> Post([FromBody] Nuevo.Ejecuta request)
    {
        var resultado = await _mediator.Send(request);
        return Ok(resultado);
    }


    [HttpPut("{id:guid}/descontar-stock")]
    public async Task<IActionResult> DescontarStock(Guid id, [FromBody] DescontarStockRequest request)
    {
        await _mediator.Send(new DescontarStockCommand.Request(id, request.Cantidad));
        return NoContent();
    }
}