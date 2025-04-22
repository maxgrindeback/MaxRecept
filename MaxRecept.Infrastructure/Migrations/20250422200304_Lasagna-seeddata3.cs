using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Lasagnaseeddata3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "lasagna_vegprep.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "lasagna_sauce.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "lasagna_milk.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 37,
                column: "ImageUrl",
                value: "lasagna_layers.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "lasagna_vegprep.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "lasagna_sauce.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "lasagna_milk.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 37,
                column: "ImageUrl",
                value: "lasagna_layers.jpg");
        }
    }
}
