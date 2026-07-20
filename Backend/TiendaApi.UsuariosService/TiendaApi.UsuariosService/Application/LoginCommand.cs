using FluentValidation;
using MediatR;
using TiendaApi.UsuariosService.Application.DTOs;
using TiendaApi.UsuariosService.Contracts;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Application;

public class LoginCommand
{
    public record Request(LoginRequest Login) : IRequest<AuthResponse>;

    public class Validator : AbstractValidator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Login.Email)
                .NotEmpty().EmailAddress().WithMessage("Email inválido.");
            RuleFor(x => x.Login.Password)
                .NotEmpty().WithMessage("La contraseña es requerida.");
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
            Usuario? usuario = await _authService.ObtenerUsuarioPorEmailAsync(request.Login.Email);

            if (usuario is null) throw new UnauthorizedAccessException("Credenciales inválidas.");

            bool passwordOk = await _authService.VerificarPasswordAsync(usuario, request.Login.Password);

            if (!passwordOk) throw new UnauthorizedAccessException("Credenciales inválidas.");

            string token = _jwtService.GenerarAccessToken(usuario.Id.ToString(), usuario.Email!);

            return new AuthResponse(AccessToken: token);
        }
    }
}