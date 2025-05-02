using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataImageFilenames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "scrambledeggsyummy.jpg", "https://maxreceptstorage.blob.core.windows.net/images/61464733-f337-4a51-8e1e-231e95339db5.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "scrambledeggs.jpg", "https://maxreceptstorage.blob.core.windows.net/images/2ba97df5-67b2-48c4-88f7-468123c77976.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "egssbread.jpeg", "https://maxreceptstorage.blob.core.windows.net/images/ecffdeba-046e-4c07-a691-708d43dbc994.jpeg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "carb.png", "https://maxreceptstorage.blob.core.windows.net/images/cd8b2f3e-3b8d-4d60-88b5-3ab923df9d7d.png" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "carbonara.jfif", "https://maxreceptstorage.blob.core.windows.net/images/c9c7e878-9136-484c-816b-d19ad3e218fa.jfif" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "tomatosauce.jpg", "https://maxreceptstorage.blob.core.windows.net/images/46738a0d-3c4b-429f-9559-2d1f5acbee6a.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "pizzaadoucg.jpg", "https://maxreceptstorage.blob.core.windows.net/images/5c71724e-5391-4896-bb7e-43cb60618f49.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "pizza.jfif", "https://maxreceptstorage.blob.core.windows.net/images/c66a66b2-1370-49f4-b57b-17b893e94a81.jfif" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "lasagna_done2.png", "https://maxreceptstorage.blob.core.windows.net/images/6209d9fa-558f-4035-9e06-862bed8ad5fc.png" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "lasagna_done.png", "https://maxreceptstorage.blob.core.windows.net/images/14ffef0f-a7be-40dc-b738-742f6b1ebbc6.png" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "scrambledeggsyummy.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "scrambledeggs.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "egssbread.jpeg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "carb.png" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "carbonara.jfif" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "tomatosauce.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "pizzaadoucg.jpg" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "pizza.jfif" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "lasagna_done.png" });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "FileName", "Url" },
                values: new object[] { "", "lasagna_done2.png" });
        }
    }
}
