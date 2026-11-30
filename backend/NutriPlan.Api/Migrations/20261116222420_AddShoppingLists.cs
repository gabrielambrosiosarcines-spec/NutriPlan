using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddShoppingLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListasCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    MenuSemanalId = table.Column<int>(type: "int", nullable: false),
                    VersionMenuGenerada = table.Column<int>(type: "int", nullable: false),
                    EsParcial = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    GeneradaEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ActualizadaEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListasCompras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListasCompras_MenusSemanales_MenuSemanalId",
                        column: x => x.MenuSemanalId,
                        principalTable: "MenusSemanales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ItemsListasCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ListaCompraId = table.Column<int>(type: "int", nullable: false),
                    AlimentoId = table.Column<int>(type: "int", nullable: false),
                    NombreAlimentoSnapshot = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    UnidadMedida = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    ActualizadoEnUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsListasCompras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemsListasCompras_Alimentos_AlimentoId",
                        column: x => x.AlimentoId,
                        principalTable: "Alimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsListasCompras_ListasCompras_ListaCompraId",
                        column: x => x.ListaCompraId,
                        principalTable: "ListasCompras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsListasCompras_AlimentoId",
                table: "ItemsListasCompras",
                column: "AlimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsListasCompras_ListaCompraId_AlimentoId_UnidadMedida",
                table: "ItemsListasCompras",
                columns: new[] { "ListaCompraId", "AlimentoId", "UnidadMedida" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ListasCompras_MenuSemanalId",
                table: "ListasCompras",
                column: "MenuSemanalId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemsListasCompras");

            migrationBuilder.DropTable(
                name: "ListasCompras");
        }
    }
}
