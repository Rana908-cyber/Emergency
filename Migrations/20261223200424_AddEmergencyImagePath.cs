using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Emergency_R_S.Migrations
{
    /// <inheritdoc />
    public partial class AddEmergencyImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiAdvice",
                table: "Emergencies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Emergencies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiAdvice",
                table: "Emergencies");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Emergencies");
        }
    }
}
