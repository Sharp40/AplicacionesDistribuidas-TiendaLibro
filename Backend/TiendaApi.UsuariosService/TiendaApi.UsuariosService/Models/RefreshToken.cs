namespace TiendaApi.UsuariosService.Models;

public class RefreshToken
{
    public Guid Id { get; set; }

    public string? Token { get; set; }

    public DateTime Expiration { get; set; }

    public bool Revoked { get; set; }

    public Guid UserId { get; set; }

    public Usuario? User { get; set; }
}
