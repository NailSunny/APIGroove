using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class AddArendaHallRentalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Duration_hours",
                table: "ArendaHalls",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ArendaHalls",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.Sql(
                """
                UPDATE ArendaHalls
                SET Status = N'Active',
                    Duration_hours = CASE
                        WHEN DATEDIFF(HOUR, Date_start, Date_end) BETWEEN 1 AND 11
                            THEN DATEDIFF(HOUR, Date_start, Date_end)
                        ELSE 1
                    END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration_hours",
                table: "ArendaHalls");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ArendaHalls");
        }
    }
}
