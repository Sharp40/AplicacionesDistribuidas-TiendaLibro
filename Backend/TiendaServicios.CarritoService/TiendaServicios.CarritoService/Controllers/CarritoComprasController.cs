using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TiendaServicios.CarritoService.Application.Commands;
using TiendaServicios.CarritoService.Application.DTOs;
using TiendaServicios.CarritoService.Application.Queries;

namespace TiendaServicios.CarritoService.Controllers;


[Authorize]
[ApiController]
[Route("api/carrito")]
public class CarritoComprasController : ControllerBase
{
    private readonly IMediator _mediator;

    public CarritoComprasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<CarritoSesionResponse>> GetMiCarrito()
    {
        var usuarioId = ObtenerUsuarioId();
        return await _mediator.Send(new ObtenerCarritoQuery.Request(usuarioId));
    }

    
    [HttpPost("producto")]
    public async Task<IActionResult> AgregarProducto([FromBody] AgregarProductoRequest request)
    {
        var usuarioId = ObtenerUsuarioId();
        await _mediator.Send(new AgregarProductoCommand.Request(
            usuarioId, request.ProductoId, request.Cantidad));
        return Ok(new { message = "Producto agregado al carrito." });
    }

    [HttpPut("producto")]
    public async Task<IActionResult> ActualizarCantidad([FromBody] AgregarProductoRequest request)
    {
        var usuarioId = ObtenerUsuarioId();
        await _mediator.Send(new ActualizarCantidadCommand.Request(
            usuarioId, request.ProductoId, request.Cantidad));
        return Ok(new { message = "Cantidad actualizada." });
    }

   
    [HttpDelete("producto/{productoId:guid}")]
    public async Task<IActionResult> EliminarProducto(Guid productoId)
    {
        var usuarioId = ObtenerUsuarioId();
        await _mediator.Send(new EliminarProductoCommand.Request(usuarioId, productoId));
        return Ok(new { message = "Producto eliminado del carrito." });
    }

    
    [HttpPost("confirmar")]
    public async Task<ActionResult<ConfirmarCompraResponse>> ConfirmarCompra()
    {
        var usuarioId = ObtenerUsuarioId();
        var resultado = await _mediator.Send(new ConfirmarCompraCommand.Request(usuarioId));
        return Ok(resultado);
    }

    private Guid ObtenerUsuarioId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("No se pudo obtener el usuario.");
        return Guid.Parse(id);
    }
}