namespace TiendaServicios.CarritoService.Models;

public class CarritoSesion
{
    public int CarritoSesionId { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public Guid UsuarioId { get; set; } 
    public bool Activo { get; set; } = true;   // false cuando se confirma la compra

    public ICollection<CarritoSesionDetalle> ListaDetalle { get; set; } = new List<CarritoSesionDetalle>();
}
