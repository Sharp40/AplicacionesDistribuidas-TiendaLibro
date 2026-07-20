namespace TiendaApi.UsuariosService.Contracts;

public interface IJwtService
{
    string GenerarAccessToken(string usuarioId, string email);
    string GenerarRefreshToken();
}
