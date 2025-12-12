using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inmobilaria_Eva2.Migrations
{
    /// <inheritdoc />
    public partial class CorregirCorreo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Correo_Corporativo",
                table: "Agentes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Correo_Corporativo",
                table: "Agentes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }
    }
}
