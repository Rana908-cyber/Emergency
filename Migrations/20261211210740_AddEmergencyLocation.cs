using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Emergency_R_S.Migrations
{
    /// <inheritdoc />
    public partial class AddEmergencyLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Emergencies",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Emergencies",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Emergencies");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Emergencies");
        }
    }
}
