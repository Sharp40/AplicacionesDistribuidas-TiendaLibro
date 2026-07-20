// Controllers/PerfilController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TiendaApi.UsuariosService.Application;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Extensions;

namespace TiendaApi.UsuariosService.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PerfilController : ControllerBase
{
    private readonly IMediator _mediator;

    public PerfilController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPerfil()
    {
        var usuarioId = User.ObtenerUsuarioId();
        var perfil = await _mediator.Send(new ObtenerPerfilQuery.Request(usuarioId));
        return Ok(perfil);
    }

    [HttpPut]
    public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilRequest request)
    {
        var usuarioId = User.ObtenerUsuarioId();
        var perfil = await _mediator.Send(new ActualizarPerfilCommand.Request(usuarioId, request));
        return Ok(perfil);
    }
}