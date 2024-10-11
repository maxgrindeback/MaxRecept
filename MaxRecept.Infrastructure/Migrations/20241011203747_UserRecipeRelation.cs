using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserRecipeRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserRecipeRelations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecipeRelations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRecipeRelations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRecipeRelations_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8301), new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8303) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8278), new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8281) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8186), new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8188) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8162), new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8164) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8069), new DateTime(2024, 10, 11, 22, 37, 47, 157, DateTimeKind.Local).AddTicks(8128) });

            migrationBuilder.CreateIndex(
                name: "IX_UserRecipeRelations_RecipeId",
                table: "UserRecipeRelations",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRecipeRelations_UserId",
                table: "UserRecipeRelations",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserRecipeRelations");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3872), new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3873) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3856), new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3857) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3838), new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3839) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3820), new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3822) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3756), new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3797) });
        }
    }
}
