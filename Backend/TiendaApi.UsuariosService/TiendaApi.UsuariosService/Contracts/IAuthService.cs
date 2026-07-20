using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Contracts;

public interface IAuthService
{
    Task<Usuario?> CrearUsuarioAsync(UsuarioRegisterRequest request);
    Task<Usuario?> ObtenerUsuarioPorEmailAsync(string email);
    Task<bool> ExisteUsuarioPorEmailAsync(string email);
    Task<bool> VerificarPasswordAsync(Usuario usuario, string password);
}
