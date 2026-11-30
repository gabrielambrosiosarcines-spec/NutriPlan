using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddWeeklyMenus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenusSemanales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<string>(type: "varchar(255)", nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    EsActual = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    PresupuestoDiarioAplicado = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    GeneradoEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ActualizadoEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AlgoritmoVersion = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenusSemanales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenusSemanales_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MenuComidas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    MenuSemanalId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    TipoComida = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    RecetaId = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    MotivoNoAsignacion = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    NombreRecetaSnapshot = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    CostoPorPorcionSnapshot = table.Column<decimal>(type: "decimal(10,4)", precision: 10, scale: 4, nullable: true),
                    TiempoPreparacionSnapshot = table.Column<int>(type: "int", nullable: true),
                    PuntajeSeleccion = table.Column<decimal>(type: "decimal(10,4)", precision: 10, scale: 4, nullable: true),
                    FueRegenerada = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FueRepetidaPorFaltaDeAlternativas = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ActualizadoEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuComidas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuComidas_MenusSemanales_MenuSemanalId",
                        column: x => x.MenuSemanalId,
                        principalTable: "MenusSemanales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MenuComidas_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_MenuComidas_MenuSemanalId_Fecha_TipoComida",
                table: "MenuComidas",
                columns: new[] { "MenuSemanalId", "Fecha", "TipoComida" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuComidas_RecetaId",
                table: "MenuComidas",
                column: "RecetaId");

            migrationBuilder.CreateIndex(
                name: "IX_MenusSemanales_UsuarioId_EsActual",
                table: "MenusSemanales",
                columns: new[] { "UsuarioId", "EsActual" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenusSemanales_UsuarioId_FechaInicio_GeneradoEnUtc",
                table: "MenusSemanales",
                columns: new[] { "UsuarioId", "FechaInicio", "GeneradoEnUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuComidas");

            migrationBuilder.DropTable(
                name: "MenusSemanales");
        }
    }
}
