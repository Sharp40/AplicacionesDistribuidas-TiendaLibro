using System.Security.Claims;

namespace TiendaApi.UsuariosService.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string ObtenerUsuarioId(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("No se pudo obtener el id del usuario.");
    }
}