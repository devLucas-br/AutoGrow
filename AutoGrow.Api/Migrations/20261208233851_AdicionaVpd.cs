using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoGrow.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaVpd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Vpd",
                table: "Sensor",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Vpd",
                table: "Sensor");
        }
    }
}
