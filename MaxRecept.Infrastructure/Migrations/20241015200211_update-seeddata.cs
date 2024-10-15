using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateseeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1458), new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1459) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1442), new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1443) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1386), new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1422) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1370), new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1371) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1304), new DateTime(2024, 10, 15, 22, 2, 11, 386, DateTimeKind.Local).AddTicks(1344) });

            migrationBuilder.UpdateData(
                table: "Units",
                keyColumn: "Id",
                keyValue: -1,
                column: "ConversionFactor",
                value: 0.23999999999999999);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                table: "Units",
                keyColumn: "Id",
                keyValue: -1,
                column: "ConversionFactor",
                value: 0.0);
        }
    }
}
