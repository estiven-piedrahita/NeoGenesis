using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeoGenesis.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TipoDinosaurios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDinosaurios", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Zonas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zonas", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Sectores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ZonaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sectores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sectores_Zonas_ZonaId",
                        column: x => x.ZonaId,
                        principalTable: "Zonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Dinosaurios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdEspecimen = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IdLaboratorio = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Especie = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    DispositivoRastreo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Ubicacion = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Zonaid = table.Column<int>(type: "int", nullable: false),
                    TipoDinosaurioId = table.Column<int>(type: "int", nullable: false),
                    SectorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dinosaurios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dinosaurios_Sectores_SectorId",
                        column: x => x.SectorId,
                        principalTable: "Sectores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dinosaurios_TipoDinosaurios_TipoDinosaurioId",
                        column: x => x.TipoDinosaurioId,
                        principalTable: "TipoDinosaurios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dinosaurios_Zonas_Zonaid",
                        column: x => x.Zonaid,
                        principalTable: "Zonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "TipoDinosaurios",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Carnívoro" },
                    { 2, "Herbívoro" },
                    { 3, "Agresivo" },
                    { 4, "Pasivo" },
                    { 5, "Terrestre" },
                    { 6, "Acuático" },
                    { 7, "Aéreo" }
                });

            migrationBuilder.InsertData(
                table: "Zonas",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Norte" },
                    { 2, "Sur" },
                    { 3, "Oriente" },
                    { 4, "Occidente" }
                });

            migrationBuilder.InsertData(
                table: "Sectores",
                columns: new[] { "Id", "Nombre", "ZonaId" },
                values: new object[,]
                {
                    { 1, "Pachely", 1 },
                    { 2, "Parque de bello", 1 },
                    { 3, "Niquia", 1 },
                    { 4, "Sabaneta", 2 },
                    { 5, "Itagüi", 2 },
                    { 6, "Envigado", 2 },
                    { 7, "Las palmas", 3 },
                    { 8, "Alto de las palmas", 3 },
                    { 9, "Rionegro", 3 },
                    { 10, "El tunel", 4 },
                    { 11, "Santa Fe", 4 },
                    { 12, "San cristobal", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dinosaurios_IdEspecimen",
                table: "Dinosaurios",
                column: "IdEspecimen",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dinosaurios_IdLaboratorio",
                table: "Dinosaurios",
                column: "IdLaboratorio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dinosaurios_SectorId",
                table: "Dinosaurios",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_Dinosaurios_TipoDinosaurioId",
                table: "Dinosaurios",
                column: "TipoDinosaurioId");

            migrationBuilder.CreateIndex(
                name: "IX_Dinosaurios_Zonaid",
                table: "Dinosaurios",
                column: "Zonaid");

            migrationBuilder.CreateIndex(
                name: "IX_Sectores_ZonaId",
                table: "Sectores",
                column: "ZonaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dinosaurios");

            migrationBuilder.DropTable(
                name: "Sectores");

            migrationBuilder.DropTable(
                name: "TipoDinosaurios");

            migrationBuilder.DropTable(
                name: "Zonas");
        }
    }
}
