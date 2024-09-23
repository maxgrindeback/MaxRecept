using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -8,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 39, DateTimeKind.Local).AddTicks(3298));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -7,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 39, DateTimeKind.Local).AddTicks(2002));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -6,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(9489));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -5,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(7977));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -4,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(7248));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -3,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -2,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(2266));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -1,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(1048));

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 51, 31, 39, DateTimeKind.Local).AddTicks(2029), new DateTime(2024, 9, 23, 20, 51, 31, 39, DateTimeKind.Local).AddTicks(2031) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(9520), new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(9521) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(8007), new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(8008) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(5159), new DateTime(2024, 9, 23, 20, 51, 31, 38, DateTimeKind.Local).AddTicks(5160) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 51, 31, 37, DateTimeKind.Local).AddTicks(8977), new DateTime(2024, 9, 23, 20, 51, 31, 37, DateTimeKind.Local).AddTicks(9021) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -8,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(6656));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -7,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(5562));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -6,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(2750));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -5,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(1569));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -4,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(861));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -3,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(8673));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -2,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(5837));

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: -1,
                column: "UploadDate",
                value: new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(4635));

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(5588), new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(5590) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(2778), new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(2779) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(1595), new DateTime(2024, 9, 23, 20, 42, 56, 949, DateTimeKind.Local).AddTicks(1597) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(8703), new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(8705) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: -1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(2543), new DateTime(2024, 9, 23, 20, 42, 56, 948, DateTimeKind.Local).AddTicks(2614) });
        }
    }
}
