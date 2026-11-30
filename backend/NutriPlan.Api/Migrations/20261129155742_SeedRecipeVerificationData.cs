using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedRecipeVerificationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                INSERT INTO InformacionNutricionalRecetas
                    (RecetaId, ProteinaGramosPorPorcion, CaloriasPorPorcion,
                     CarbohidratosGramosPorPorcion, GrasasGramosPorPorcion,
                     EstadoVerificacion, FuenteVerificacion, Observacion)
                SELECT 1, 17.1, 484.9, 79.5, 12.4, 'Verificada',
                       'USDA FoodData Central: FNDDS FDC 2708489; SR Legacy FDC 171265, 173944.',
                       '1 porción: 60 g avena, 250 ml leche y 1 banano mediano (118 g).'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1 FROM InformacionNutricionalRecetas WHERE RecetaId = 1
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO InformacionNutricionalRecetas
                    (RecetaId, ProteinaGramosPorPorcion, CaloriasPorPorcion,
                     CarbohidratosGramosPorPorcion, GrasasGramosPorPorcion,
                     EstadoVerificacion, FuenteVerificacion, Observacion)
                SELECT 2, 13.8, 173.0, 7.4, 9.7, 'Verificada',
                       'USDA FoodData Central: SR Legacy FDC 171287, 170457, 170000.',
                       '1 porción: 2 huevos (100 g), 100 g tomate y 30 g cebolla.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1 FROM InformacionNutricionalRecetas WHERE RecetaId = 2
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO InformacionNutricionalRecetas
                    (RecetaId, ProteinaGramosPorPorcion, CaloriasPorPorcion,
                     CarbohidratosGramosPorPorcion, GrasasGramosPorPorcion,
                     EstadoVerificacion, FuenteVerificacion, Observacion)
                SELECT 3, 68.0, 488.8, 38.7, 7.0, 'Verificada',
                       'USDA FoodData Central: SR Legacy FDC 171140, 168878, 170393, 170000.',
                       '1 porción: 200 g pollo cocido, 100 g arroz cocido, 80 g zanahoria y 30 g cebolla.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1 FROM InformacionNutricionalRecetas WHERE RecetaId = 3
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO InformacionNutricionalRecetas
                    (RecetaId, ProteinaGramosPorPorcion, CaloriasPorPorcion,
                     CarbohidratosGramosPorPorcion, GrasasGramosPorPorcion,
                     EstadoVerificacion, FuenteVerificacion, Observacion)
                SELECT 4, 9.9, 219.5, 32.5, 5.2, 'Verificada',
                       'USDA FoodData Central: SR Legacy FDC 171287, 170457, 168878.',
                       '1 porción: 1 huevo (50 g), 100 g tomate y 180 g arroz cocido.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1 FROM InformacionNutricionalRecetas WHERE RecetaId = 4
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO RecetasRestriccionesAlimentarias
                    (RecetaId, PreferenciaAlimentariaId, Estado,
                     FuenteVerificacion, Observacion)
                SELECT 1, 3, 'NoCompatible',
                       'Revisión del catálogo NutriPlan.',
                       'La avena del catálogo no está certificada sin gluten.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM RecetasRestriccionesAlimentarias
                    WHERE RecetaId = 1 AND PreferenciaAlimentariaId = 3
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO RecetasRestriccionesAlimentarias
                    (RecetaId, PreferenciaAlimentariaId, Estado,
                     FuenteVerificacion, Observacion)
                SELECT 2, 3, 'Compatible',
                       'Revisión de ingredientes e instrucciones del catálogo.',
                       'Huevo, tomate y cebolla; no se indican trigo, cebada, centeno ni derivados.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM RecetasRestriccionesAlimentarias
                    WHERE RecetaId = 2 AND PreferenciaAlimentariaId = 3
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO RecetasRestriccionesAlimentarias
                    (RecetaId, PreferenciaAlimentariaId, Estado,
                     FuenteVerificacion, Observacion)
                SELECT 3, 3, 'Compatible',
                       'Revisión de ingredientes e instrucciones del catálogo.',
                       'Pollo, arroz, zanahoria y cebolla; no se indican trigo, cebada, centeno ni derivados.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM RecetasRestriccionesAlimentarias
                    WHERE RecetaId = 3 AND PreferenciaAlimentariaId = 3
                );
                """);

            migrationBuilder.Sql(
                """
                INSERT INTO RecetasRestriccionesAlimentarias
                    (RecetaId, PreferenciaAlimentariaId, Estado,
                     FuenteVerificacion, Observacion)
                SELECT 4, 3, 'Compatible',
                       'Revisión de ingredientes e instrucciones del catálogo.',
                       'Huevo, tomate y arroz; no se indican trigo, cebada, centeno ni derivados.'
                FROM (SELECT 1) AS seed
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM RecetasRestriccionesAlimentarias
                    WHERE RecetaId = 4 AND PreferenciaAlimentariaId = 3
                );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se eliminan datos durante un rollback para preservar filas
            // existentes que pudieran haber sido cargadas por otro proceso.
        }
    }
}
