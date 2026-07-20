namespace TiendaApi.UsuariosService.Application.DTOs;

public record ActualizarPerfilRequest(
    string Nombre,
    string Apellido,
    string? Telefono
);
