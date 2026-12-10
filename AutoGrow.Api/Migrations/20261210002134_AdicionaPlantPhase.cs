using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoGrow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaPlantPhase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlantPhase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "text", nullable: false),
                    VpdMin = table.Column<double>(type: "double precision", nullable: false),
                    VpdMax = table.Column<double>(type: "double precision", nullable: false),
                    Ativa = table.Column<bool>(type: "boolean", nullable: false),
                    AtivadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantPhase", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PlantPhase",
                columns: new[] { "Id", "Ativa", "AtivadaEm", "Nome", "VpdMax", "VpdMin" },
                values: new object[,]
                {
                    { 1, false, null, "Plântula", 0.80000000000000004, 0.40000000000000002 },
                    { 2, true, new DateTime(2026, 12, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Vegetativo", 1.2, 0.80000000000000004 },
                    { 3, false, null, "Floração", 1.6000000000000001, 1.2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlantPhase");
        }
    }
}
