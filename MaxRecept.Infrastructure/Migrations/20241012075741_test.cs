using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
