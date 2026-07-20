// Application/UsuarioCrearCommand.cs
using FluentValidation;
using MediatR;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Contracts;
using TiendaApi.UsuariosService.Exceptions;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Application;

public class UsuarioCrearCommand
{
    public record Request(UsuarioRegisterRequest Usuarios) : IRequest<AuthResponse>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Usuarios.Nombre)
                .NotEmpty().WithMessage("El nombre es requerido.");
            RuleFor(x => x.Usuarios.Apellido)
                .NotEmpty().WithMessage("El apellido es requerido.");
            RuleFor(x => x.Usuarios.Email)
                .NotEmpty().WithMessage("El email es requerido.")
                .EmailAddress().WithMessage("El email es inválido.");
            RuleFor(x => x.Usuarios.Password)
                .NotEmpty()
                .MinimumLength(6)
                .Matches("[A-Z]").WithMessage("La contraseña debe tener al menos una mayúscula.")
                .Matches("[a-z]").WithMessage("La contraseña debe tener al menos una minúscula.")
                .Matches("[^a-zA-Z0-9]").WithMessage("La contraseña debe tener al menos un carácter especial.");
        }
    }

    public class Handler : IRequestHandler<Request, AuthResponse>
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        public Handler(IAuthService authService, IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        public async Task<AuthResponse> Handle(Request request, CancellationToken ct)
        {
            bool existe = await _authService.ExisteUsuarioPorEmailAsync(request.Usuarios.Email);
            if (existe) throw new BusinessException("El email ya está registrado.");


            Usuario? usuario = await _authService.CrearUsuarioAsync(request.Usuarios);

            if (usuario is null) throw new BusinessException("Error al crear el usuario.");

            string token = _jwtService.GenerarAccessToken(usuario.Id.ToString(), usuario.Email!);

            return new AuthResponse(AccessToken: token);
        }
    }
}