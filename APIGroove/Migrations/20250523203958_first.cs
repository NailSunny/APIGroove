using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIGroove.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    Id_hall = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number_hall = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is_Rentable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.Id_hall);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id_trainer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_trainer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Familia_trainer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Information = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id_trainer);
                });

            migrationBuilder.CreateTable(
                name: "TypeClasses",
                columns: table => new
                {
                    Id_type = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeClasses", x => x.Id_type);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id_user = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_user = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Familia_user = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Balance = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id_user);
                });

            migrationBuilder.CreateTable(
                name: "Abonements",
                columns: table => new
                {
                    Id_abonement = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_abonement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Id_type = table.Column<int>(type: "int", nullable: false),
                    Is_private = table.Column<bool>(type: "bit", nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kol_classes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Abonements", x => x.Id_abonement);
                    table.ForeignKey(
                        name: "FK_Abonements_TypeClasses_Id_type",
                        column: x => x.Id_type,
                        principalTable: "TypeClasses",
                        principalColumn: "Id_type",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroupClasses",
                columns: table => new
                {
                    Id_group_class = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_type = table.Column<int>(type: "int", nullable: false),
                    Id_trainer = table.Column<int>(type: "int", nullable: false),
                    DateTime_start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Id_hall = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupClasses", x => x.Id_group_class);
                    table.ForeignKey(
                        name: "FK_GroupClasses_Halls_Id_hall",
                        column: x => x.Id_hall,
                        principalTable: "Halls",
                        principalColumn: "Id_hall",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupClasses_Trainers_Id_trainer",
                        column: x => x.Id_trainer,
                        principalTable: "Trainers",
                        principalColumn: "Id_trainer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupClasses_TypeClasses_Id_type",
                        column: x => x.Id_type,
                        principalTable: "TypeClasses",
                        principalColumn: "Id_type",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArendaHalls",
                columns: table => new
                {
                    Id_arenda = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Id_hall = table.Column<int>(type: "int", nullable: false),
                    Date_start = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_end = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_arenda = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price_hour = table.Column<int>(type: "int", nullable: false),
                    Sum = table.Column<int>(type: "int", nullable: false),
                    Is_busy = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArendaHalls", x => x.Id_arenda);
                    table.ForeignKey(
                        name: "FK_ArendaHalls_Halls_Id_hall",
                        column: x => x.Id_hall,
                        principalTable: "Halls",
                        principalColumn: "Id_hall",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArendaHalls_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersClasses",
                columns: table => new
                {
                    Id_pers_class = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Id_trainer = table.Column<int>(type: "int", nullable: false),
                    Id_type = table.Column<int>(type: "int", nullable: false),
                    Date_pers_class = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Id_hall = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersClasses", x => x.Id_pers_class);
                    table.ForeignKey(
                        name: "FK_PersClasses_Halls_Id_hall",
                        column: x => x.Id_hall,
                        principalTable: "Halls",
                        principalColumn: "Id_hall",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersClasses_Trainers_Id_trainer",
                        column: x => x.Id_trainer,
                        principalTable: "Trainers",
                        principalColumn: "Id_trainer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersClasses_TypeClasses_Id_type",
                        column: x => x.Id_type,
                        principalTable: "TypeClasses",
                        principalColumn: "Id_type",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersClasses_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    Id_purchase = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Summa = table.Column<int>(type: "int", nullable: false),
                    Date_purchase = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Discount = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.Id_purchase);
                    table.ForeignKey(
                        name: "FK_Purchases_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ActiveAbonements",
                columns: table => new
                {
                    Id_active = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Id_abonement = table.Column<int>(type: "int", nullable: false),
                    Ostatok = table.Column<int>(type: "int", nullable: false),
                    Date_activation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Date_end = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActiveAbonements", x => x.Id_active);
                    table.ForeignKey(
                        name: "FK_ActiveAbonements_Abonements_Id_abonement",
                        column: x => x.Id_abonement,
                        principalTable: "Abonements",
                        principalColumn: "Id_abonement",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActiveAbonements_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AbonementId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Abonements_AbonementId",
                        column: x => x.AbonementId,
                        principalTable: "Abonements",
                        principalColumn: "Id_abonement",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sostavs",
                columns: table => new
                {
                    Id_sostav = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_purchase = table.Column<int>(type: "int", nullable: false),
                    Id_abonement = table.Column<int>(type: "int", nullable: false),
                    Kol = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sostavs", x => x.Id_sostav);
                    table.ForeignKey(
                        name: "FK_Sostavs_Abonements_Id_abonement",
                        column: x => x.Id_abonement,
                        principalTable: "Abonements",
                        principalColumn: "Id_abonement",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sostavs_Purchases_Id_purchase",
                        column: x => x.Id_purchase,
                        principalTable: "Purchases",
                        principalColumn: "Id_purchase",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegistryLists",
                columns: table => new
                {
                    Id_registry = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_user = table.Column<int>(type: "int", nullable: false),
                    Id_class = table.Column<int>(type: "int", nullable: false),
                    Id_active = table.Column<int>(type: "int", nullable: false),
                    Date_registry = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistryLists", x => x.Id_registry);
                    table.ForeignKey(
                        name: "FK_RegistryLists_ActiveAbonements_Id_active",
                        column: x => x.Id_active,
                        principalTable: "ActiveAbonements",
                        principalColumn: "Id_active",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistryLists_GroupClasses_Id_class",
                        column: x => x.Id_class,
                        principalTable: "GroupClasses",
                        principalColumn: "Id_group_class",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegistryLists_Users_Id_user",
                        column: x => x.Id_user,
                        principalTable: "Users",
                        principalColumn: "Id_user",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Abonements_Id_type",
                table: "Abonements",
                column: "Id_type");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveAbonements_Id_abonement",
                table: "ActiveAbonements",
                column: "Id_abonement");

            migrationBuilder.CreateIndex(
                name: "IX_ActiveAbonements_Id_user",
                table: "ActiveAbonements",
                column: "Id_user");

            migrationBuilder.CreateIndex(
                name: "IX_ArendaHalls_Id_hall",
                table: "ArendaHalls",
                column: "Id_hall");

            migrationBuilder.CreateIndex(
                name: "IX_ArendaHalls_Id_user",
                table: "ArendaHalls",
                column: "Id_user");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_AbonementId",
                table: "CartItems",
                column: "AbonementId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_UserId",
                table: "CartItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupClasses_Id_hall",
                table: "GroupClasses",
                column: "Id_hall");

            migrationBuilder.CreateIndex(
                name: "IX_GroupClasses_Id_trainer",
                table: "GroupClasses",
                column: "Id_trainer");

            migrationBuilder.CreateIndex(
                name: "IX_GroupClasses_Id_type",
                table: "GroupClasses",
                column: "Id_type");

            migrationBuilder.CreateIndex(
                name: "IX_PersClasses_Id_hall",
                table: "PersClasses",
                column: "Id_hall");

            migrationBuilder.CreateIndex(
                name: "IX_PersClasses_Id_trainer",
                table: "PersClasses",
                column: "Id_trainer");

            migrationBuilder.CreateIndex(
                name: "IX_PersClasses_Id_type",
                table: "PersClasses",
                column: "Id_type");

            migrationBuilder.CreateIndex(
                name: "IX_PersClasses_Id_user",
                table: "PersClasses",
                column: "Id_user");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_Id_user",
                table: "Purchases",
                column: "Id_user");

            migrationBuilder.CreateIndex(
                name: "IX_RegistryLists_Id_active",
                table: "RegistryLists",
                column: "Id_active");

            migrationBuilder.CreateIndex(
                name: "IX_RegistryLists_Id_class",
                table: "RegistryLists",
                column: "Id_class");

            migrationBuilder.CreateIndex(
                name: "IX_RegistryLists_Id_user",
                table: "RegistryLists",
                column: "Id_user");

            migrationBuilder.CreateIndex(
                name: "IX_Sostavs_Id_abonement",
                table: "Sostavs",
                column: "Id_abonement");

            migrationBuilder.CreateIndex(
                name: "IX_Sostavs_Id_purchase",
                table: "Sostavs",
                column: "Id_purchase");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArendaHalls");

            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "PersClasses");

            migrationBuilder.DropTable(
                name: "RegistryLists");

            migrationBuilder.DropTable(
                name: "Sostavs");

            migrationBuilder.DropTable(
                name: "ActiveAbonements");

            migrationBuilder.DropTable(
                name: "GroupClasses");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropTable(
                name: "Abonements");

            migrationBuilder.DropTable(
                name: "Halls");

            migrationBuilder.DropTable(
                name: "Trainers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "TypeClasses");
        }
    }
}
