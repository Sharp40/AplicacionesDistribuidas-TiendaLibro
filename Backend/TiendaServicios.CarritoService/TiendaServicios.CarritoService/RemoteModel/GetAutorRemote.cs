namespace TiendaServicios.CarritoService.RemoteModel;

public class GetAutorRemote
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public Guid? AutorLibroGuid { get; set; }
}