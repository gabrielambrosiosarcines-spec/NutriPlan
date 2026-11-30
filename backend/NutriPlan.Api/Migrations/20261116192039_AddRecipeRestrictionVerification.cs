using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeRestrictionVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InformacionNutricionalRecetas",
                columns: table => new
                {
                    RecetaId = table.Column<int>(type: "int", nullable: false),
                    ProteinaGramosPorPorcion = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                    CaloriasPorPorcion = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                    CarbohidratosGramosPorPorcion = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                    GrasasGramosPorPorcion = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                    EstadoVerificacion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    FuenteVerificacion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true),
                    Observacion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InformacionNutricionalRecetas", x => x.RecetaId);
                    table.ForeignKey(
                        name: "FK_InformacionNutricionalRecetas_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RecetasRestriccionesAlimentarias",
                columns: table => new
                {
                    RecetaId = table.Column<int>(type: "int", nullable: false),
                    PreferenciaAlimentariaId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    FuenteVerificacion = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true),
                    Observacion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecetasRestriccionesAlimentarias", x => new { x.RecetaId, x.PreferenciaAlimentariaId });
                    table.ForeignKey(
                        name: "FK_RecetasRestriccionesAlimentarias_PreferenciasAlimentarias_Pr~",
                        column: x => x.PreferenciaAlimentariaId,
                        principalTable: "PreferenciasAlimentarias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecetasRestriccionesAlimentarias_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_RecetasRestriccionesAlimentarias_PreferenciaAlimentariaId",
                table: "RecetasRestriccionesAlimentarias",
                column: "PreferenciaAlimentariaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InformacionNutricionalRecetas");

            migrationBuilder.DropTable(
                name: "RecetasRestriccionesAlimentarias");
        }
    }
}
