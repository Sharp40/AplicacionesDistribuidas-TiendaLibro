namespace TiendaApi.AutorService.Application;

public class AutorDto
{
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public required Guid AutorLibroGuid { get; set; }
}
