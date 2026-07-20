using TiendaServicios.CarritoService.RemoteModel;
using TiendaServicios.CarritoService.RemoteResponse;

namespace TiendaServicios.CarritoService.Application.DTOs;

public class CarritoDetalleSesionResponse
{
    public Guid? LibroId { get; set; }
    public string? TituloLibro { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public DateOnly? FechaPublicacion { get; set; }
    public GetAutorRemote? Autor { get; set; }
}