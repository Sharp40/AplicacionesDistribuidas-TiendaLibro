namespace TiendaServicios.CarritoService.RemoteModel;

public class LibroRemote
{
    public Guid? LibreriaMaterialId { get; set; }
    public string? Titulo { get; set; }
    public DateOnly? FechaPublicacion { get; set; }  
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public Guid? AutorLibro { get; set; }
}
