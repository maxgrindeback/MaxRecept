using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class servings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Servings",
                table: "Recipes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate", "Servings" },
                values: new object[] { new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8296), new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8297), 2 });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate", "Servings" },
                values: new object[] { new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8278), new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8279), 2 });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate", "Servings" },
                values: new object[] { new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8259), new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8261), 2 });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate", "Servings" },
                values: new object[] { new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8203), new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8204), 1 });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate", "Servings" },
                values: new object[] { new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8121), new DateTime(2024, 10, 5, 21, 32, 26, 650, DateTimeKind.Local).AddTicks(8175), 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Servings",
                table: "Recipes");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1067), new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1068) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1051), new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1052) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1031), new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(1033) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(951), new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(952) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(878), new DateTime(2024, 10, 5, 15, 11, 8, 941, DateTimeKind.Local).AddTicks(925) });
        }
    }
}
