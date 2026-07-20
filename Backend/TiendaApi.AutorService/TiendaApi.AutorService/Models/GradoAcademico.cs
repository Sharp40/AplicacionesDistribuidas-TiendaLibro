namespace TiendaApi.AutorService.Models;

public class GradoAcademico
{
    public int GradoAcademicoId { get; set; }
    public required string Nombre { get; set; }
    public required string CentroAcademico { get; set; }
    public DateOnly? FechaGrado { get; set; }


    public int AutorLibroId { get; set; }
    public AutorLibro? AutorLibro { get; set; }


    public Guid GradoAcademicoGuid { get; set; }
}
