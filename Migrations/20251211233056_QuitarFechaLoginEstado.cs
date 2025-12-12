using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inmobilaria_Eva2.Migrations
{
    /// <inheritdoc />
    public partial class QuitarFechaLoginEstado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Esta_Activo",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "Fecha_Registro",
                table: "Logins");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Esta_Activo",
                table: "Logins",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha_Registro",
                table: "Logins",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
