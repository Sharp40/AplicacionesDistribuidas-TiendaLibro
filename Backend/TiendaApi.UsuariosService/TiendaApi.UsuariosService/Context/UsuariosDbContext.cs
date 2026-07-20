using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TiendaApi.UsuariosService.Models;

namespace TiendaApi.UsuariosService.Context;

public class UsuariosDbContext : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>
{
    public UsuariosDbContext(DbContextOptions<UsuariosDbContext> options) : base(options) { }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
}
