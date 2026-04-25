using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoGenesis.Migrations
{
    /// <inheritdoc />
    public partial class AddChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdEspecimen",
                table: "Dinosaurios",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "IdLaboratorio",
                table: "Dinosaurios",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdEspecimen",
                table: "Dinosaurios");

            migrationBuilder.DropColumn(
                name: "IdLaboratorio",
                table: "Dinosaurios");
        }
    }
}
