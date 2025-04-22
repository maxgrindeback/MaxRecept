using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Lasagnaseeddata2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Image",
                columns: new[] { "Id", "RecipeId", "Url" },
                values: new object[] { 10, 7, "lasagna_done2.png" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
