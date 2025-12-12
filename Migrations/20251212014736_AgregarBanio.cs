using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inmobilaria_Eva2.Migrations
{
    /// <inheritdoc />
    public partial class AgregarBanio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Banios",
                table: "Viviendas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Banios",
                table: "Viviendas");
        }
    }
}
