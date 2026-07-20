namespace TiendaApi.AutorService.Models;

public class AutorLibro
{
    public int AutorLibroId { get; set; }
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public required Guid AutorLibroGuid { get; set; }



    public ICollection<GradoAcademico>? ListaGradoAcademico { get; set; }
}
