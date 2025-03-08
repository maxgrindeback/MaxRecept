using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Rating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rating",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rating", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rating_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 246, DateTimeKind.Local).AddTicks(2255), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(3697) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6870) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6897), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6898) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6923), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6924) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6948), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6948) });

            migrationBuilder.CreateIndex(
                name: "IX_Rating_RecipeId",
                table: "Rating",
                column: "RecipeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rating");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8757), new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8775) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8799), new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8818), new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8819) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8839), new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8839) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8858), new DateTime(2025, 3, 7, 21, 23, 10, 664, DateTimeKind.Local).AddTicks(8859) });
        }
    }
}
