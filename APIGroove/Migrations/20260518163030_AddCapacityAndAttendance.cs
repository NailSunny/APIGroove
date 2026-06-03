using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class AddCapacityAndAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Attendance",
                table: "RegistryLists",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Attendance",
                table: "PersClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                table: "PersClasses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Max_capacity",
                table: "GroupClasses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Attendance",
                table: "RegistryLists");

            migrationBuilder.DropColumn(
                name: "Attendance",
                table: "PersClasses");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "PersClasses");

            migrationBuilder.DropColumn(
                name: "Max_capacity",
                table: "GroupClasses");
        }
    }
}
