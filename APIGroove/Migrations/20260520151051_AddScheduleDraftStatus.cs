using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class AddScheduleDraftStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersClasses_Users_Id_user",
                table: "PersClasses");

            migrationBuilder.AlterColumn<int>(
                name: "Id_user",
                table: "PersClasses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "PersClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Published");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "GroupClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Published");

            migrationBuilder.CreateTable(
                name: "TrainerTypeClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_trainer = table.Column<int>(type: "int", nullable: false),
                    Id_type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerTypeClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainerTypeClasses_Trainers_Id_trainer",
                        column: x => x.Id_trainer,
                        principalTable: "Trainers",
                        principalColumn: "Id_trainer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainerTypeClasses_TypeClasses_Id_type",
                        column: x => x.Id_type,
                        principalTable: "TypeClasses",
                        principalColumn: "Id_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainerTypeClasses_Id_trainer",
                table: "TrainerTypeClasses",
                column: "Id_trainer");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerTypeClasses_Id_type",
                table: "TrainerTypeClasses",
                column: "Id_type");

            migrationBuilder.AddForeignKey(
                name: "FK_PersClasses_Users_Id_user",
                table: "PersClasses",
                column: "Id_user",
                principalTable: "Users",
                principalColumn: "Id_user");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersClasses_Users_Id_user",
                table: "PersClasses");

            migrationBuilder.DropTable(
                name: "TrainerTypeClasses");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PersClasses");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "GroupClasses");

            migrationBuilder.AlterColumn<int>(
                name: "Id_user",
                table: "PersClasses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PersClasses_Users_Id_user",
                table: "PersClasses",
                column: "Id_user",
                principalTable: "Users",
                principalColumn: "Id_user",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
