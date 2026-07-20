using MediatR;
using Microsoft.AspNetCore.Identity;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Application;

public class ObtenerPerfilQuery
{
    public record Request(string UsuarioId) : IRequest<PerfilResponse>;

    public class Handler : IRequestHandler<Request, PerfilResponse>
    {
        private readonly UserManager<Usuario> _userManager;

        public Handler(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        public async Task<PerfilResponse> Handle(Request request, CancellationToken ct)
        {
            var usuario = await _userManager.FindByIdAsync(request.UsuarioId)
                ?? throw new Exceptions.BusinessException("Usuario no encontrado.");

            return new PerfilResponse(
                Nombre: usuario.Nombre ?? string.Empty,
                Apellido: usuario.Apellido ?? string.Empty,
                Email: usuario.Email ?? string.Empty,
                Telefono: usuario.PhoneNumber
            );
        }
    }
}