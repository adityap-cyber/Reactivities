using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updatemigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PinCode",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "Activities",
                newName: "Venue");

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Activities",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Activities",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "Venue",
                table: "Activities",
                newName: "State");

            migrationBuilder.AddColumn<int>(
                name: "PinCode",
                table: "Activities",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
