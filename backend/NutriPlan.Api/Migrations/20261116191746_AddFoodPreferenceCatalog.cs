using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodPreferenceCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PreferenciasAlimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_0900_ai_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreferenciasAlimentos", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AlimentosPreferenciasAlimentos",
                columns: table => new
                {
                    AlimentoId = table.Column<int>(type: "int", nullable: false),
                    PreferenciaAlimentoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlimentosPreferenciasAlimentos", x => new { x.AlimentoId, x.PreferenciaAlimentoId });
                    table.ForeignKey(
                        name: "FK_AlimentosPreferenciasAlimentos_Alimentos_AlimentoId",
                        column: x => x.AlimentoId,
                        principalTable: "Alimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlimentosPreferenciasAlimentos_PreferenciasAlimentos_Prefere~",
                        column: x => x.PreferenciaAlimentoId,
                        principalTable: "PreferenciasAlimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UsuariosPreferenciasAlimentos",
                columns: table => new
                {
                    UsuarioId = table.Column<string>(type: "varchar(255)", nullable: false),
                    PreferenciaAlimentoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosPreferenciasAlimentos", x => new { x.UsuarioId, x.PreferenciaAlimentoId });
                    table.ForeignKey(
                        name: "FK_UsuariosPreferenciasAlimentos_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuariosPreferenciasAlimentos_PreferenciasAlimentos_Preferen~",
                        column: x => x.PreferenciaAlimentoId,
                        principalTable: "PreferenciasAlimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "PreferenciasAlimentos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pollo" },
                    { 2, "Verduras" },
                    { 3, "Carnes" },
                    { 4, "Pescado" },
                    { 5, "Frutas" },
                    { 6, "Legumbres" }
                });

            migrationBuilder.InsertData(
                table: "AlimentosPreferenciasAlimentos",
                columns: new[] { "AlimentoId", "PreferenciaAlimentoId" },
                values: new object[,]
                {
                    { 3, 5 },
                    { 5, 2 },
                    { 6, 2 },
                    { 7, 1 },
                    { 9, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlimentosPreferenciasAlimentos_PreferenciaAlimentoId",
                table: "AlimentosPreferenciasAlimentos",
                column: "PreferenciaAlimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_PreferenciasAlimentos_Nombre",
                table: "PreferenciasAlimentos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosPreferenciasAlimentos_PreferenciaAlimentoId",
                table: "UsuariosPreferenciasAlimentos",
                column: "PreferenciaAlimentoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlimentosPreferenciasAlimentos");

            migrationBuilder.DropTable(
                name: "UsuariosPreferenciasAlimentos");

            migrationBuilder.DropTable(
                name: "PreferenciasAlimentos");
        }
    }
}
