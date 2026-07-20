using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Application;

public class ActualizarPerfilCommand
{
    public record Request(string UsuarioId, ActualizarPerfilRequest Perfil) : IRequest<PerfilResponse>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Perfil.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .MaximumLength(50).WithMessage("El nombre no puede superar 50 caracteres.");

            RuleFor(x => x.Perfil.Apellido)
                .NotEmpty().WithMessage("El apellido es requerido.")
                .MaximumLength(50).WithMessage("El apellido no puede superar 50 caracteres.");

            RuleFor(x => x.Perfil.Telefono)
                .Matches(@"^\+?[0-9]{7,15}$")
                .WithMessage("El teléfono no tiene un formato válido.")
                .When(x => !string.IsNullOrEmpty(x.Perfil.Telefono));
        }
    }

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

            usuario.Nombre = request.Perfil.Nombre;
            usuario.Apellido = request.Perfil.Apellido;
            usuario.PhoneNumber = request.Perfil.Telefono;

            var result = await _userManager.UpdateAsync(usuario);

            if (!result.Succeeded)
            {
                var errores = result.Errors
                    .ToDictionary(e => e.Code, e => new[] { e.Description });
                throw new Exceptions.ValidationException(errores);
            }

            return new PerfilResponse(
                Nombre: usuario.Nombre,
                Apellido: usuario.Apellido,
                Email: usuario.Email ?? string.Empty,
                Telefono: usuario.PhoneNumber
            );
        }
    }
}
