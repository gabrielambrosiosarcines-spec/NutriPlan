using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodPreferencesAndExclusions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PreferenciasAlimentarias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreferenciasAlimentarias", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UsuariosAlimentosExcluidos",
                columns: table => new
                {
                    UsuarioId = table.Column<string>(type: "varchar(255)", nullable: false),
                    AlimentoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosAlimentosExcluidos", x => new { x.UsuarioId, x.AlimentoId });
                    table.ForeignKey(
                        name: "FK_UsuariosAlimentosExcluidos_Alimentos_AlimentoId",
                        column: x => x.AlimentoId,
                        principalTable: "Alimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuariosAlimentosExcluidos_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UsuariosPreferenciasAlimentarias",
                columns: table => new
                {
                    UsuarioId = table.Column<string>(type: "varchar(255)", nullable: false),
                    PreferenciaAlimentariaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosPreferenciasAlimentarias", x => new { x.UsuarioId, x.PreferenciaAlimentariaId });
                    table.ForeignKey(
                        name: "FK_UsuariosPreferenciasAlimentarias_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuariosPreferenciasAlimentarias_PreferenciasAlimentarias_Pr~",
                        column: x => x.PreferenciaAlimentariaId,
                        principalTable: "PreferenciasAlimentarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "PreferenciasAlimentarias",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Evita carnes y pescados.", "Vegetariana" },
                    { 2, "Evita productos de origen animal.", "Vegana" },
                    { 3, "Evita alimentos que contienen gluten.", "Sin gluten" },
                    { 4, "Evita alimentos que contienen lactosa.", "Sin lactosa" },
                    { 5, "Prioriza alimentos con mayor aporte proteico.", "Alta en proteínas" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PreferenciasAlimentarias_Nombre",
                table: "PreferenciasAlimentarias",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosAlimentosExcluidos_AlimentoId",
                table: "UsuariosAlimentosExcluidos",
                column: "AlimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosPreferenciasAlimentarias_PreferenciaAlimentariaId",
                table: "UsuariosPreferenciasAlimentarias",
                column: "PreferenciaAlimentariaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsuariosAlimentosExcluidos");

            migrationBuilder.DropTable(
                name: "UsuariosPreferenciasAlimentarias");

            migrationBuilder.DropTable(
                name: "PreferenciasAlimentarias");
        }
    }
}
