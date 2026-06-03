using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class MergeTrainersIntoUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- 1. Новое поле на Users ---
            migrationBuilder.AddColumn<string>(
                name: "Information",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            // --- 2. Перенос данных Trainers → Users (стратегия A) ---
            migrationBuilder.Sql("""
                -- Проверка дубликатов email до уникального индекса
                IF EXISTS (
                    SELECT 1 FROM Users
                    WHERE Email IS NOT NULL AND LTRIM(RTRIM(Email)) <> ''
                    GROUP BY LOWER(LTRIM(RTRIM(Email)))
                    HAVING COUNT(*) > 1
                )
                BEGIN
                    RAISERROR (N'Миграция остановлена: в Users есть дубликаты Email. Устраните их вручную.', 16, 1);
                    RETURN;
                END;

                -- Синхронизация связанных учёток
                UPDATE u SET
                    u.Information = COALESCE(u.Information, t.Information),
                    u.Photo = COALESCE(NULLIF(LTRIM(RTRIM(u.Photo)), N''), t.Photo),
                    u.Name_user = COALESCE(NULLIF(LTRIM(RTRIM(u.Name_user)), N''), t.Name_trainer),
                    u.Familia_user = COALESCE(NULLIF(LTRIM(RTRIM(u.Familia_user)), N''), t.Familia_trainer),
                    u.Patronymic = COALESCE(u.Patronymic, t.Patronymic),
                    u.DateOfBirth = COALESCE(u.DateOfBirth, t.DateOfBirth),
                    u.Role = N'Trainer'
                FROM Users u
                INNER JOIN Trainers t ON u.TrainerId = t.Id_trainer;

                -- Тренеры без User: создать учётку с уникальным служебным email
                INSERT INTO Users (Name_user, Familia_user, Patronymic, DateOfBirth, Photo, Information, Email, Password, Phone, Balance, Role)
                SELECT
                    t.Name_trainer,
                    t.Familia_trainer,
                    t.Patronymic,
                    t.DateOfBirth,
                    t.Photo,
                    t.Information,
                    CONCAT(N'trainer_', t.Id_trainer, N'@migrate.groove.local'),
                    N'ChangeMe1!',
                    NULL,
                    0,
                    N'Trainer'
                FROM Trainers t
                WHERE NOT EXISTS (
                    SELECT 1 FROM Users u WHERE u.TrainerId = t.Id_trainer
                );

                CREATE TABLE #TrainerMap (
                    Id_trainer INT NOT NULL PRIMARY KEY,
                    Id_user INT NOT NULL
                );

                INSERT INTO #TrainerMap (Id_trainer, Id_user)
                SELECT t.Id_trainer, u.Id_user
                FROM Trainers t
                INNER JOIN Users u ON u.TrainerId = t.Id_trainer;

                INSERT INTO #TrainerMap (Id_trainer, Id_user)
                SELECT t.Id_trainer, u.Id_user
                FROM Trainers t
                INNER JOIN Users u ON u.Email = CONCAT(N'trainer_', t.Id_trainer, N'@migrate.groove.local')
                WHERE NOT EXISTS (SELECT 1 FROM #TrainerMap m WHERE m.Id_trainer = t.Id_trainer);

                IF EXISTS (SELECT 1 FROM Trainers t WHERE NOT EXISTS (SELECT 1 FROM #TrainerMap m WHERE m.Id_trainer = t.Id_trainer))
                BEGIN
                    RAISERROR (N'Миграция остановлена: не для всех Trainers найден Id_user.', 16, 1);
                    RETURN;
                END;

                IF EXISTS (SELECT 1 FROM GroupClasses gc WHERE NOT EXISTS (SELECT 1 FROM #TrainerMap m WHERE m.Id_trainer = gc.Id_trainer))
                BEGIN
                    RAISERROR (N'Миграция остановлена: GroupClasses с неизвестным Id_trainer.', 16, 1);
                    RETURN;
                END;

                IF EXISTS (SELECT 1 FROM PersClasses pc WHERE NOT EXISTS (SELECT 1 FROM #TrainerMap m WHERE m.Id_trainer = pc.Id_trainer))
                BEGIN
                    RAISERROR (N'Миграция остановлена: PersClasses с неизвестным Id_trainer.', 16, 1);
                    RETURN;
                END;

                IF EXISTS (SELECT 1 FROM TrainerTypeClasses tt WHERE NOT EXISTS (SELECT 1 FROM #TrainerMap m WHERE m.Id_trainer = tt.Id_trainer))
                BEGIN
                    RAISERROR (N'Миграция остановлена: TrainerTypeClasses с неизвестным Id_trainer.', 16, 1);
                    RETURN;
                END;

                DROP TABLE #TrainerMap;
                """);

            // --- 3. Снять FK на Trainers до переназначения Id (иначе UPDATE падает с 547) ---
            migrationBuilder.DropForeignKey(
                name: "FK_GroupClasses_Trainers_Id_trainer",
                table: "GroupClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_PersClasses_Trainers_Id_trainer",
                table: "PersClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainerTypeClasses_Trainers_Id_trainer",
                table: "TrainerTypeClasses");

            migrationBuilder.Sql("""
                UPDATE gc SET gc.Id_trainer = m.Id_user
                FROM GroupClasses gc
                INNER JOIN (
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.TrainerId = t.Id_trainer
                    UNION
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.Email = CONCAT(N'trainer_', t.Id_trainer, N'@migrate.groove.local')
                ) m ON m.Id_trainer = gc.Id_trainer;

                UPDATE pc SET pc.Id_trainer = m.Id_user
                FROM PersClasses pc
                INNER JOIN (
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.TrainerId = t.Id_trainer
                    UNION
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.Email = CONCAT(N'trainer_', t.Id_trainer, N'@migrate.groove.local')
                ) m ON m.Id_trainer = pc.Id_trainer;

                UPDATE tt SET tt.Id_trainer = m.Id_user
                FROM TrainerTypeClasses tt
                INNER JOIN (
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.TrainerId = t.Id_trainer
                    UNION
                    SELECT t.Id_trainer, u.Id_user
                    FROM Trainers t
                    INNER JOIN Users u ON u.Email = CONCAT(N'trainer_', t.Id_trainer, N'@migrate.groove.local')
                ) m ON m.Id_trainer = tt.Id_trainer;
                """);

            // --- 4. GroupClasses: переименование Id_trainer → Id_user ---

            migrationBuilder.RenameColumn(
                name: "Id_trainer",
                table: "GroupClasses",
                newName: "Id_user");

            migrationBuilder.RenameIndex(
                name: "IX_GroupClasses_Id_trainer",
                table: "GroupClasses",
                newName: "IX_GroupClasses_Id_user");

            // --- 5. PersClasses: Id_trainer → Id_user_trainer (клиент уже в Id_user) ---
            migrationBuilder.RenameColumn(
                name: "Id_trainer",
                table: "PersClasses",
                newName: "Id_user_trainer");

            migrationBuilder.RenameIndex(
                name: "IX_PersClasses_Id_trainer",
                table: "PersClasses",
                newName: "IX_PersClasses_Id_user_trainer");

            // --- 6. TrainerTypeClasses: Id_trainer → Id_user ---
            migrationBuilder.RenameColumn(
                name: "Id_trainer",
                table: "TrainerTypeClasses",
                newName: "Id_user");

            migrationBuilder.RenameIndex(
                name: "IX_TrainerTypeClasses_Id_trainer",
                table: "TrainerTypeClasses",
                newName: "IX_TrainerTypeClasses_Id_user");

            // --- 7. Users: убрать связь с Trainers ---
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Trainers_TrainerId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TrainerId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "TrainerId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Trainers");

            // --- 8. Новые FK на Users ---
            migrationBuilder.AddForeignKey(
                name: "FK_GroupClasses_Users_Id_user",
                table: "GroupClasses",
                column: "Id_user",
                principalTable: "Users",
                principalColumn: "Id_user",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PersClasses_Users_Id_user_trainer",
                table: "PersClasses",
                column: "Id_user_trainer",
                principalTable: "Users",
                principalColumn: "Id_user",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainerTypeClasses_Users_Id_user",
                table: "TrainerTypeClasses",
                column: "Id_user",
                principalTable: "Users",
                principalColumn: "Id_user",
                onDelete: ReferentialAction.Cascade);

            // --- 9. Ограничения Users (Fluent API шага 2) ---
            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name_user",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Familia_user",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Patronymic",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Photo",
                table: "Users",
                type: "nvarchar(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role",
                table: "Users",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Users_Email", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Users_Role", table: "Users");

            migrationBuilder.AlterColumn<string>(name: "Role", table: "Users", type: "nvarchar(max)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(32)", oldMaxLength: 32);
            migrationBuilder.AlterColumn<string>(name: "Email", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(256)", oldMaxLength: 256, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Phone", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(32)", oldMaxLength: 32, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Name_user", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(100)", oldMaxLength: 100, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Familia_user", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(100)", oldMaxLength: 100, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Patronymic", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(100)", oldMaxLength: 100, oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Photo", table: "Users", type: "nvarchar(max)", nullable: true, oldClrType: typeof(string), oldType: "nvarchar(512)", oldMaxLength: 512, oldNullable: true);

            migrationBuilder.DropForeignKey(name: "FK_TrainerTypeClasses_Users_Id_user", table: "TrainerTypeClasses");
            migrationBuilder.DropForeignKey(name: "FK_PersClasses_Users_Id_user_trainer", table: "PersClasses");
            migrationBuilder.DropForeignKey(name: "FK_GroupClasses_Users_Id_user", table: "GroupClasses");

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id_trainer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Familia_trainer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Information = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name_trainer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Patronymic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table => table.PrimaryKey("PK_Trainers", x => x.Id_trainer));

            migrationBuilder.AddColumn<int>(
                name: "TrainerId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                -- Обратный перенос: Id_user тренера снова как Id_trainer (потеря соответствия identity)
                INSERT INTO Trainers (Name_trainer, Familia_trainer, Patronymic, DateOfBirth, Photo, Information)
                SELECT Name_user, Familia_user, Patronymic, DateOfBirth, Photo, Information
                FROM Users WHERE Role = N'Trainer';

                UPDATE u SET u.TrainerId = t.Id_trainer
                FROM Users u
                INNER JOIN Trainers t ON t.Name_trainer = u.Name_user AND t.Familia_trainer = u.Familia_user
                WHERE u.Role = N'Trainer';
                """);

            migrationBuilder.RenameColumn(name: "Id_user", table: "TrainerTypeClasses", newName: "Id_trainer");
            migrationBuilder.RenameIndex(name: "IX_TrainerTypeClasses_Id_user", table: "TrainerTypeClasses", newName: "IX_TrainerTypeClasses_Id_trainer");

            migrationBuilder.RenameColumn(name: "Id_user_trainer", table: "PersClasses", newName: "Id_trainer");
            migrationBuilder.RenameIndex(name: "IX_PersClasses_Id_user_trainer", table: "PersClasses", newName: "IX_PersClasses_Id_trainer");

            migrationBuilder.RenameColumn(name: "Id_user", table: "GroupClasses", newName: "Id_trainer");
            migrationBuilder.RenameIndex(name: "IX_GroupClasses_Id_user", table: "GroupClasses", newName: "IX_GroupClasses_Id_trainer");

            migrationBuilder.AddForeignKey(name: "FK_TrainerTypeClasses_Trainers_Id_trainer", table: "TrainerTypeClasses", column: "Id_trainer", principalTable: "Trainers", principalColumn: "Id_trainer", onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(name: "FK_PersClasses_Trainers_Id_trainer", table: "PersClasses", column: "Id_trainer", principalTable: "Trainers", principalColumn: "Id_trainer", onDelete: ReferentialAction.Cascade);
            migrationBuilder.AddForeignKey(name: "FK_GroupClasses_Trainers_Id_trainer", table: "GroupClasses", column: "Id_trainer", principalTable: "Trainers", principalColumn: "Id_trainer", onDelete: ReferentialAction.Cascade);

            migrationBuilder.CreateIndex(name: "IX_Users_TrainerId", table: "Users", column: "TrainerId", unique: true, filter: "[TrainerId] IS NOT NULL");
            migrationBuilder.AddForeignKey(name: "FK_Users_Trainers_TrainerId", table: "Users", column: "TrainerId", principalTable: "Trainers", principalColumn: "Id_trainer");

            migrationBuilder.DropColumn(name: "Information", table: "Users");
        }
    }
}
