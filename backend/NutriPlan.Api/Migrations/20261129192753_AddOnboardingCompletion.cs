using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddOnboardingCompletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OnboardingCompletado",
                table: "PerfilesUsuarios",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            // Los perfiles existentes ya superaron el flujo previo al onboarding.
            migrationBuilder.Sql(
                "UPDATE `PerfilesUsuarios` SET `OnboardingCompletado` = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OnboardingCompletado",
                table: "PerfilesUsuarios");
        }
    }
}
