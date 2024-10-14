using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class stepimage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Steps",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5645), new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5646) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5629), new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5630) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5610), new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5612) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5594), new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5596) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5494), new DateTime(2024, 10, 14, 19, 36, 11, 801, DateTimeKind.Local).AddTicks(5539) });

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -22,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -21,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -20,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -19,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -18,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -17,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -16,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -15,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -14,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -13,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -12,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -11,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -10,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -9,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -8,
                column: "ImageUrl",
                value: "pizzaadoucg.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -7,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -6,
                column: "ImageUrl",
                value: "carbonara.jfif");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -5,
                column: "ImageUrl",
                value: "carb.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -4,
                column: "ImageUrl",
                value: "pizzaadoucg.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -3,
                column: "ImageUrl",
                value: "tomatosauce.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -2,
                column: "ImageUrl",
                value: "carbonara.jfif");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: -1,
                column: "ImageUrl",
                value: "pizza.jfif");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Steps");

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
        }
    }
}
