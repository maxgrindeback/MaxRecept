using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ModifiedDate",
                value: new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864));

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864) });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                column: "ModifiedDate",
                value: new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6870));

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
        }
    }
}
