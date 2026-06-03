using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistryListCancellationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Date_cancelled",
                table: "RegistryLists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "RegistryLists",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "Active");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date_cancelled",
                table: "RegistryLists");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RegistryLists");
        }
    }
}
