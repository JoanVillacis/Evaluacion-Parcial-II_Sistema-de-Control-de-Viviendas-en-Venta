using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inmobilaria_Eva2.Migrations
{
    /// <inheritdoc />
    public partial class AgregarHabitaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Habitaciones",
                table: "Viviendas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Habitaciones",
                table: "Viviendas");
        }
    }
}
