// Services/AuthService.cs
using Microsoft.AspNetCore.Identity;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Contracts;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<Usuario> _userManager;

    public AuthService(UserManager<Usuario> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Usuario?> CrearUsuarioAsync(UsuarioRegisterRequest request)
    {
        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            FechaCreacion = DateTime.UtcNow,
        };

        var result = await _userManager.CreateAsync(usuario, request.Password);

        return result.Succeeded ? usuario : null;
    }

    public async Task<bool> ExisteUsuarioPorEmailAsync(string email)
        => await _userManager.FindByEmailAsync(email) is not null;

    public async Task<Usuario?> ObtenerUsuarioPorEmailAsync(string email)
        => await _userManager.FindByEmailAsync(email);

    public async Task<bool> VerificarPasswordAsync(Usuario usuario, string password)
        => await _userManager.CheckPasswordAsync(usuario, password);
}