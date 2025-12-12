using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inmobilaria_Eva2.Migrations
{
    /// <inheritdoc />
    public partial class CreacionBaseDatosCodeFirst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agentes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Completo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Codigo_Empleado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Telefono_Contacto = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo_Corporativo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Esta_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agentes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Cliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Numero_Identidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Telefono_Movil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo_Personal = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Esta_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estados_Vivienda",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion_Estado = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados_Vivienda", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Correo_Acceso = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Clave_Encriptada = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Rol_Permisos = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Id_Agente = table.Column<int>(type: "int", nullable: true),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Esta_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Logins_Agentes_Id_Agente",
                        column: x => x.Id_Agente,
                        principalTable: "Agentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Viviendas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Direccion_Inmueble = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Precio_Venta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Metros_Cuadrados = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Descripcion_Detallada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id_Estado = table.Column<int>(type: "int", nullable: false),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Esta_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Viviendas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Viviendas_Estados_Vivienda_Id_Estado",
                        column: x => x.Id_Estado,
                        principalTable: "Estados_Vivienda",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Contratos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha_Firma = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Monto_Acordado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observaciones_Venta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id_Agente = table.Column<int>(type: "int", nullable: false),
                    Id_Cliente = table.Column<int>(type: "int", nullable: false),
                    Id_Vivienda = table.Column<int>(type: "int", nullable: false),
                    Fecha_Registro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Esta_Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contratos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contratos_Agentes_Id_Agente",
                        column: x => x.Id_Agente,
                        principalTable: "Agentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contratos_Clientes_Id_Cliente",
                        column: x => x.Id_Cliente,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contratos_Viviendas_Id_Vivienda",
                        column: x => x.Id_Vivienda,
                        principalTable: "Viviendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Estados_Vivienda",
                columns: new[] { "Id", "Descripcion_Estado" },
                values: new object[,]
                {
                    { 1, "Disponible" },
                    { 2, "Reservada" },
                    { 3, "Vendida" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agentes_Codigo_Empleado",
                table: "Agentes",
                column: "Codigo_Empleado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Numero_Identidad",
                table: "Clientes",
                column: "Numero_Identidad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_Id_Agente",
                table: "Contratos",
                column: "Id_Agente");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_Id_Cliente",
                table: "Contratos",
                column: "Id_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_Contratos_Id_Vivienda",
                table: "Contratos",
                column: "Id_Vivienda",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Logins_Correo_Acceso",
                table: "Logins",
                column: "Correo_Acceso",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Logins_Id_Agente",
                table: "Logins",
                column: "Id_Agente",
                unique: true,
                filter: "[Id_Agente] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Viviendas_Id_Estado",
                table: "Viviendas",
                column: "Id_Estado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contratos");

            migrationBuilder.DropTable(
                name: "Logins");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Viviendas");

            migrationBuilder.DropTable(
                name: "Agentes");

            migrationBuilder.DropTable(
                name: "Estados_Vivienda");
        }
    }
}
