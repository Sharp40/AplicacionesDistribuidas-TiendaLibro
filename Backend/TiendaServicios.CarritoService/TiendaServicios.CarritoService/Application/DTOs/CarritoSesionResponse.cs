namespace TiendaServicios.CarritoService.Application.DTOs;

public class CarritoSesionResponse
{
    public int CarritoId { get; set; }
    public DateTime? FechaCreacionSesion { get; set; }
    public List<CarritoDetalleSesionResponse>? ListaProductos { get; set; }
    public decimal Total { get; set; }
    public bool ServicioLibrosDisponible { get; set; } = true;
    public bool ServicioAutoresDisponible { get; set; } = true;
}