using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodAndRecipeCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alimentos", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    Instrucciones = table.Column<string>(type: "longtext", nullable: false),
                    TiempoPreparacionMinutos = table.Column<int>(type: "int", nullable: false),
                    Porciones = table.Column<int>(type: "int", nullable: false),
                    CostoEstimado = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TipoComida = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RecetaIngredientes",
                columns: table => new
                {
                    RecetaId = table.Column<int>(type: "int", nullable: false),
                    AlimentoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false),
                    UnidadMedida = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecetaIngredientes", x => new { x.RecetaId, x.AlimentoId });
                    table.ForeignKey(
                        name: "FK_RecetaIngredientes_Alimentos_AlimentoId",
                        column: x => x.AlimentoId,
                        principalTable: "Alimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecetaIngredientes_Recetas_RecetaId",
                        column: x => x.RecetaId,
                        principalTable: "Recetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Alimentos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Avena" },
                    { 2, "Leche" },
                    { 3, "Banano" },
                    { 4, "Huevo" },
                    { 5, "Tomate" },
                    { 6, "Cebolla" },
                    { 7, "Pechuga de pollo" },
                    { 8, "Arroz" },
                    { 9, "Zanahoria" }
                });

            migrationBuilder.InsertData(
                table: "Recetas",
                columns: new[] { "Id", "CostoEstimado", "Descripcion", "Instrucciones", "Nombre", "Porciones", "TiempoPreparacionMinutos", "TipoComida" },
                values: new object[,]
                {
                    { 1, 1.50m, "Avena cremosa con leche y banano.", "Cocinar la avena con la leche y servir con el banano en rodajas.", "Avena con banano", 1, 10, "Desayuno" },
                    { 2, 2.25m, "Omelette de huevo con tomate y cebolla.", "Sofreír el tomate y la cebolla, agregar el huevo batido y cocinar hasta cuajar.", "Omelette de tomate", 1, 15, "Desayuno" },
                    { 3, 5.75m, "Pechuga de pollo acompañada de arroz y zanahoria.", "Cocinar el arroz, preparar la pechuga a la plancha y saltear la zanahoria con la cebolla.", "Pollo con arroz y zanahoria", 1, 35, "Almuerzo" },
                    { 4, 3.25m, "Arroz salteado con huevo y tomate.", "Saltear el tomate, agregar el arroz cocido y mezclar con el huevo hasta que esté listo.", "Arroz con huevo y tomate", 1, 25, "Cena" }
                });

            migrationBuilder.InsertData(
                table: "RecetaIngredientes",
                columns: new[] { "AlimentoId", "RecetaId", "Cantidad", "UnidadMedida" },
                values: new object[,]
                {
                    { 1, 1, 60m, "g" },
                    { 2, 1, 250m, "ml" },
                    { 3, 1, 1m, "unidad" },
                    { 4, 2, 2m, "unidades" },
                    { 5, 2, 100m, "g" },
                    { 6, 2, 30m, "g" },
                    { 6, 3, 30m, "g" },
                    { 7, 3, 200m, "g" },
                    { 8, 3, 100m, "g" },
                    { 9, 3, 80m, "g" },
                    { 4, 4, 1m, "unidad" },
                    { 5, 4, 100m, "g" },
                    { 8, 4, 180m, "g" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alimentos_Nombre",
                table: "Alimentos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecetaIngredientes_AlimentoId",
                table: "RecetaIngredientes",
                column: "AlimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_TipoComida",
                table: "Recetas",
                column: "TipoComida");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecetaIngredientes");

            migrationBuilder.DropTable(
                name: "Alimentos");

            migrationBuilder.DropTable(
                name: "Recetas");
        }
    }
}
