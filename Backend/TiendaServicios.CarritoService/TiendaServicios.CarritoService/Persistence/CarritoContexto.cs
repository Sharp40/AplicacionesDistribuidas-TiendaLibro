using Microsoft.EntityFrameworkCore;
using TiendaServicios.CarritoService.Models;

namespace TiendaServicios.CarritoService.Persistence;

public class CarritoContexto : DbContext
{
    public CarritoContexto(DbContextOptions<CarritoContexto> options) : base(options) { }

    public DbSet<CarritoSesion> CarritoSesion { get; set; }
    public DbSet<CarritoSesionDetalle> CarritoSesionDetalle { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CarritoSesion>()
        .HasIndex(c => new { c.UsuarioId, c.Activo });
    }
}