using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatacomments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeNote_AspNetUsers_UserId",
                table: "RecipeNote");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeNote_Recipes_RecipeId",
                table: "RecipeNote");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeNote",
                table: "RecipeNote");

            migrationBuilder.RenameTable(
                name: "RecipeNote",
                newName: "RecipeNotes");

            migrationBuilder.RenameColumn(
                name: "ModifiedDate",
                table: "Recipes",
                newName: "ModifiedDateUtc");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Recipes",
                newName: "CreatedDateUtc");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeNote_UserId",
                table: "RecipeNotes",
                newName: "IX_RecipeNotes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeNote_RecipeId",
                table: "RecipeNotes",
                newName: "IX_RecipeNotes_RecipeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeNotes",
                table: "RecipeNotes",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "CreatedAtUtc", "DisplayName", "IpAddress", "IsDeleted", "ParentId", "RecipeId", "Text", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 3, 26, 15, 12, 44, 0, DateTimeKind.Utc), "Carl Åkersson", "185.212.45.98", false, null, 1, "Ja vad ska man säga, det är ägg", null },
                    { 2, new DateTime(2025, 3, 26, 15, 13, 44, 0, DateTimeKind.Utc), "maximus", "185.212.66.55", false, 1, 1, "Värt att kommentera bara för att säga det?", "769adaa3-8848-48e2-8a6b-cbe6d977e643" },
                    { 3, new DateTime(2025, 3, 26, 15, 13, 44, 0, DateTimeKind.Utc), "max.grindeback@outlook.com", "444.555.22.33", false, null, 1, "Det var bra och enkelt att laga men det var alldeles för lite salt. Jag älskar salt. Allså på riktigt ääälskar! Så om du är som jag och älskar salt så skulle jag rekommendera att du har mer salt än vad som står i receptet. Speciellt ifall du ska äta í vardagsrummet och inte har salt där inne så kan det vara bra att salta tillräckligt i förväg.", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 4, new DateTime(2025, 3, 27, 11, 15, 1, 0, DateTimeKind.Utc), "maximus", "185.212.66.55", false, 3, 1, "Vänta borde jag ha mer eller mindre salt än vad som står?", "769adaa3-8848-48e2-8a6b-cbe6d977e643" },
                    { 5, new DateTime(2025, 3, 27, 19, 55, 12, 0, DateTimeKind.Utc), "max.grindeback@outlook.com", "444.555.22.33", false, 4, 1, "Mer salt. Kan du inte läsa eller?", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 6, new DateTime(2025, 3, 27, 19, 55, 12, 0, DateTimeKind.Utc), "max.grindeback@outlook.com", "444.555.22.33", true, null, 1, "Denna kommentar är borttagen", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 7, new DateTime(2025, 3, 27, 19, 55, 12, 0, DateTimeKind.Utc), "max.grindeback@outlook.com", "444.555.22.33", true, null, 1, "Här skriver jag något dumt så kommentaren kommer bli borttagen", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 8, new DateTime(2025, 3, 28, 19, 55, 12, 0, DateTimeKind.Utc), null, "444.555.22.39", false, 7, 1, "Oj det var väl lite onödigt att säga så", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 9, new DateTime(2025, 3, 26, 15, 12, 44, 0, DateTimeKind.Utc), "Carl Åkersson", "185.212.45.98", false, null, 6, "Woooow det var såå gott", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_RecipeId",
                table: "Comments",
                column: "RecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeNotes_AspNetUsers_UserId",
                table: "RecipeNotes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeNotes_Recipes_RecipeId",
                table: "RecipeNotes",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeNotes_AspNetUsers_UserId",
                table: "RecipeNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_RecipeNotes_Recipes_RecipeId",
                table: "RecipeNotes");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecipeNotes",
                table: "RecipeNotes");

            migrationBuilder.RenameTable(
                name: "RecipeNotes",
                newName: "RecipeNote");

            migrationBuilder.RenameColumn(
                name: "ModifiedDateUtc",
                table: "Recipes",
                newName: "ModifiedDate");

            migrationBuilder.RenameColumn(
                name: "CreatedDateUtc",
                table: "Recipes",
                newName: "CreatedDate");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeNotes_UserId",
                table: "RecipeNote",
                newName: "IX_RecipeNote_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RecipeNotes_RecipeId",
                table: "RecipeNote",
                newName: "IX_RecipeNote_RecipeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecipeNote",
                table: "RecipeNote",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeNote_AspNetUsers_UserId",
                table: "RecipeNote",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeNote_Recipes_RecipeId",
                table: "RecipeNote",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
