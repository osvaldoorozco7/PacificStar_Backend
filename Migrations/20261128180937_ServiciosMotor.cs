using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacificStarBackend.Migrations
{
    /// <inheritdoc />
    public partial class ServiciosMotor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "fecha_servicio",
                table: "unidades",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ultimo_servicio",
                table: "unidades",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "horas_motor",
                table: "bitacoras",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "servicios",
                columns: table => new
                {
                    unidad_id = table.Column<int>(type: "int", nullable: false),
                    horas_motor = table.Column<int>(type: "int", nullable: false),
                    fecha_servicio = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_servicios", x => x.unidad_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "servicios");

            migrationBuilder.DropColumn(
                name: "fecha_servicio",
                table: "unidades");

            migrationBuilder.DropColumn(
                name: "ultimo_servicio",
                table: "unidades");

            migrationBuilder.DropColumn(
                name: "horas_motor",
                table: "bitacoras");
        }
    }
}
