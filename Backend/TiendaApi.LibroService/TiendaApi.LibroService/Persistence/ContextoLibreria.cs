using Microsoft.EntityFrameworkCore;
using TiendaApi.LibroService.Models;

namespace TiendaApi.LibroService.Persistence;

public class ContextoLibreria : DbContext
{
    public ContextoLibreria(DbContextOptions<ContextoLibreria> options) : base(options) { }

    public DbSet<LibreriaMaterial> LibreriaMaterial { get; set; }
}
