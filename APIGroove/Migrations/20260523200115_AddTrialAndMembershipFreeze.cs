using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class AddTrialAndMembershipFreeze : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FreezeStartDate",
                table: "Purchases",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FreezeStartDate",
                table: "ActiveAbonements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id_purchase",
                table: "ActiveAbonements",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ActiveAbonements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.AddColumn<bool>(
                name: "IsTrial",
                table: "Abonements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ActiveAbonements_Id_purchase",
                table: "ActiveAbonements",
                column: "Id_purchase");

            migrationBuilder.AddForeignKey(
                name: "FK_ActiveAbonements_Purchases_Id_purchase",
                table: "ActiveAbonements",
                column: "Id_purchase",
                principalTable: "Purchases",
                principalColumn: "Id_purchase");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActiveAbonements_Purchases_Id_purchase",
                table: "ActiveAbonements");

            migrationBuilder.DropIndex(
                name: "IX_ActiveAbonements_Id_purchase",
                table: "ActiveAbonements");

            migrationBuilder.DropColumn(
                name: "FreezeStartDate",
                table: "Purchases");

            migrationBuilder.DropColumn(
                name: "FreezeStartDate",
                table: "ActiveAbonements");

            migrationBuilder.DropColumn(
                name: "Id_purchase",
                table: "ActiveAbonements");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ActiveAbonements");

            migrationBuilder.DropColumn(
                name: "IsTrial",
                table: "Abonements");
        }
    }
}
