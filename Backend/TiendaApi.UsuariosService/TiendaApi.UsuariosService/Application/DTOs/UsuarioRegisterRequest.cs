namespace TiendaApi.UsuariosService.Application.DTOs;

public record UsuarioRegisterRequest(string Nombre, string Apellido, string Email, string Password);
