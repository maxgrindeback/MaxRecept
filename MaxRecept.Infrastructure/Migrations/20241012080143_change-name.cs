using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRecipeRelations_AspNetUsers_UserId",
                table: "UserRecipeRelations");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRecipeRelations_Recipes_RecipeId",
                table: "UserRecipeRelations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRecipeRelations",
                table: "UserRecipeRelations");

            migrationBuilder.RenameTable(
                name: "UserRecipeRelations",
                newName: "UserRecipes");

            migrationBuilder.RenameIndex(
                name: "IX_UserRecipeRelations_UserId",
                table: "UserRecipes",
                newName: "IX_UserRecipes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRecipeRelations_RecipeId",
                table: "UserRecipes",
                newName: "IX_UserRecipes_RecipeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRecipes",
                table: "UserRecipes",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2573), new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2574) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2555), new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2557) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2468), new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2469) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2452), new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2453) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2381), new DateTime(2024, 10, 12, 10, 1, 42, 688, DateTimeKind.Local).AddTicks(2420) });

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecipes_AspNetUsers_UserId",
                table: "UserRecipes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecipes_Recipes_RecipeId",
                table: "UserRecipes",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserRecipes_AspNetUsers_UserId",
                table: "UserRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRecipes_Recipes_RecipeId",
                table: "UserRecipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRecipes",
                table: "UserRecipes");

            migrationBuilder.RenameTable(
                name: "UserRecipes",
                newName: "UserRecipeRelations");

            migrationBuilder.RenameIndex(
                name: "IX_UserRecipes_UserId",
                table: "UserRecipeRelations",
                newName: "IX_UserRecipeRelations_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRecipes_RecipeId",
                table: "UserRecipeRelations",
                newName: "IX_UserRecipeRelations_RecipeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRecipeRelations",
                table: "UserRecipeRelations",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1969), new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1970) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1953), new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1954) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1936), new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1937) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1920), new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1921) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1851), new DateTime(2024, 10, 12, 9, 57, 40, 808, DateTimeKind.Local).AddTicks(1891) });

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecipeRelations_AspNetUsers_UserId",
                table: "UserRecipeRelations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRecipeRelations_Recipes_RecipeId",
                table: "UserRecipeRelations",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
