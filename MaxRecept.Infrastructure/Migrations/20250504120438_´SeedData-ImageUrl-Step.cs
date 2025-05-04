using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataImageUrlStep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/d8491b30-f0d5-448c-9270-02d42b1c5200.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/27041598-4a54-451b-ae86-1601267d5d9b.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/30af65bb-ddad-4178-9f5c-89984a329d1e.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/12a3653e-4245-4fca-a1b1-5df23a580bf3.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/194d1757-2d90-4fd0-90fc-1d0d2f0616dd.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 37,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/285dab55-66e9-4841-8c05-e5de25d50dba.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "https://maxreceptstorage.blob.core.windows.net/images/1d4af084-a030-4ea0-a4e6-07e5e0f4fea5.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "pizza.jfif");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "carbonara.jfif");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "tomatosauce.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "pizzaadoucg.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "carb.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "carbonara.jfif");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "pizzaadoucg.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "lasagna_vegprep.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "lasagna_meat.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "lasagna_sauce.png");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "lasagna_butter.png");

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

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "lasagna_done.png");
        }
    }
}
