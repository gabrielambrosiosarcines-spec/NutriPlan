using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriPlan.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddProfilePhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "FotoPerfil",
                table: "PerfilesUsuarios",
                type: "mediumblob",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FotoPerfilActualizadaEnUtc",
                table: "PerfilesUsuarios",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FotoPerfilTipoContenido",
                table: "PerfilesUsuarios",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoPerfil",
                table: "PerfilesUsuarios");

            migrationBuilder.DropColumn(
                name: "FotoPerfilActualizadaEnUtc",
                table: "PerfilesUsuarios");

            migrationBuilder.DropColumn(
                name: "FotoPerfilTipoContenido",
                table: "PerfilesUsuarios");
        }
    }
}
