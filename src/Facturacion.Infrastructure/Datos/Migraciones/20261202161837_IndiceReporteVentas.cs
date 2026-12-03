using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Facturacion.Infrastructure.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class IndiceReporteVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Facturas_Estado_Fecha",
                table: "Facturas",
                columns: new[] { "Estado", "Fecha" })
                .Annotation("SqlServer:Include", new[] { "ClienteId", "Subtotal", "Iva", "Total" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Facturas_Estado_Fecha",
                table: "Facturas");
        }
    }
}
