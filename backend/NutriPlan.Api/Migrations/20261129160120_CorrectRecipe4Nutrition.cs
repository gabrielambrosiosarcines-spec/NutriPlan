using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class CorrectRecipe4Nutrition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE InformacionNutricionalRecetas
                SET GrasasGramosPorPorcion = 5.5
                WHERE RecetaId = 4
                  AND GrasasGramosPorPorcion = 5.2
                  AND ProteinaGramosPorPorcion = 9.9
                  AND CaloriasPorPorcion = 219.5
                  AND CarbohidratosGramosPorPorcion = 32.5
                  AND EstadoVerificacion = 'Verificada';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se revierte el valor para evitar sobrescribir datos corregidos.
        }
    }
}
