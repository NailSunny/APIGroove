using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class MakePersClassTypeNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersClasses_TypeClasses_Id_type",
                table: "PersClasses");

            migrationBuilder.AlterColumn<int>(
                name: "Id_type",
                table: "PersClasses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_PersClasses_TypeClasses_Id_type",
                table: "PersClasses",
                column: "Id_type",
                principalTable: "TypeClasses",
                principalColumn: "Id_type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersClasses_TypeClasses_Id_type",
                table: "PersClasses");

            migrationBuilder.AlterColumn<int>(
                name: "Id_type",
                table: "PersClasses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PersClasses_TypeClasses_Id_type",
                table: "PersClasses",
                column: "Id_type",
                principalTable: "TypeClasses",
                principalColumn: "Id_type",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
