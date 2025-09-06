using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen_Acosta_J.Migrations
{
    /// <inheritdoc />
    public partial class Negocios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    FechaFundacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IngresosMensuales = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NumeroEmpleados = table.Column<int>(type: "int", nullable: false),
                    Propietario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AntiguedadAnios = table.Column<int>(type: "int", nullable: false),
                    EsFranquicia = table.Column<bool>(type: "bit", nullable: false),
                    UltimaInspeccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValorInventario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstaActiva = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Negocios");
        }
    }
}
