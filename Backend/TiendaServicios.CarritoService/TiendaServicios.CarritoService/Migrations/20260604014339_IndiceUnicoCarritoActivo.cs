using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaServicios.CarritoService.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUnicoCarritoActivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CarritoSesion_UsuarioId_Activo",
                table: "CarritoSesion",
                columns: new[] { "UsuarioId", "Activo" },
                unique: true,
                filter: "Activo = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarritoSesion_UsuarioId_Activo",
                table: "CarritoSesion");
        }
    }
}
