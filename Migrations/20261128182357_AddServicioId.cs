using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PacificStarBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddServicioId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_servicios",
                table: "servicios");

            migrationBuilder.AddColumn<int>(
                name: "servicio_id",
                table: "servicios",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_servicios",
                table: "servicios",
                column: "servicio_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_servicios",
                table: "servicios");

            migrationBuilder.DropColumn(
                name: "servicio_id",
                table: "servicios");

            migrationBuilder.AddPrimaryKey(
                name: "PK_servicios",
                table: "servicios",
                column: "unidad_id");
        }
    }
}
