namespace TiendaServicios.CarritoService.Models;

public class CarritoSesionDetalle
{
    public int CarritoSesionDetalleId { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid ProductoSeleccionado { get; set; }  
    public int Cantidad { get; set; } = 1;

    public int CarritoSesionId { get; set; }
    public CarritoSesion? CarritoSesion { get; set; }
}
