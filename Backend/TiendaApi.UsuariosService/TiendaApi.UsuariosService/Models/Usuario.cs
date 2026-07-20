using Microsoft.AspNetCore.Identity;

namespace TiendaApi.UsuariosService.Models;

public class Usuario : IdentityUser<Guid>
{
    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
