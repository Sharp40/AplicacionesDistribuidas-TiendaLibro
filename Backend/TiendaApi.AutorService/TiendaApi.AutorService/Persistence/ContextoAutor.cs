using Microsoft.EntityFrameworkCore;
using TiendaApi.AutorService.Models;

namespace TiendaApi.AutorService.Persistence;

public class ContextoAutor : DbContext
{
    public ContextoAutor(DbContextOptions<ContextoAutor> options) : base(options) { }


    public DbSet<AutorLibro> AutorLibro  { get; set; }
    public DbSet<GradoAcademico> GradoAcademico  { get; set; }
}
