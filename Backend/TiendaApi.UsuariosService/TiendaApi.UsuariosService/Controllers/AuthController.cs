using MediatR;
using Microsoft.AspNetCore.Mvc;
using TiendaApi.UsuariosService.Application;
using TiendaApi.UsuariosService.Application.DTOs;

namespace TiendaApi.UsuariosService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UsuarioRegisterRequest request)
    {
        var response = await _mediator.Send(new UsuarioCrearCommand.Request(request));
        SetAuthCookie(response.AccessToken);
        return Ok(new { message = "Usuario creado correctamente." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _mediator.Send(new LoginCommand.Request(request));
        SetAuthCookie(response.AccessToken);
        return Ok(new { message = "Login correcto." });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("access_token");
        return Ok(new { message = "Sesión cerrada." });
    }

    private void SetAuthCookie(string token)
    {
        Response.Cookies.Append("access_token", token, new CookieOptions
        {
            HttpOnly = true,               // JS no puede leerla
            Secure = false,               // Solo HTTP
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddMinutes(20),
        });
    }



}