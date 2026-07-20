using TiendaServicios.CarritoService.RemoteModel;

namespace TiendaServicios.CarritoService.RemoteResponse;

public record AutorRemoteResponse
{
    public GetAutorRemote? Autor { get; init; }
    public bool Resultado { get; init; }
    public string? ErrorMessage{ get; set; }
}
