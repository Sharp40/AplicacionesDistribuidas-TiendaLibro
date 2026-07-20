namespace TiendaApi.UsuariosService.Application.DTOs;

public record PerfilResponse(
    string Nombre,
    string Apellido,
    string Email,
    string? Telefono
);