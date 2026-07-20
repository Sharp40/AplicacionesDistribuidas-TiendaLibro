using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaApi.LibroService.Migrations
{
    /// <inheritdoc />
    public partial class AddPrecioStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Precio",
                table: "LibreriaMaterial",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "LibreriaMaterial",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Precio",
                table: "LibreriaMaterial");

            migrationBuilder.DropColumn(
                name: "Stock",
                table: "LibreriaMaterial");
        }
    }
}
