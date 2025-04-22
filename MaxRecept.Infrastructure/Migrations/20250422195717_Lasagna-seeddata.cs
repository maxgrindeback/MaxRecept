using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Lasagnaseeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "CreatedAtUtc", "DisplayName", "IpAddress", "IsDeleted", "ParentId", "RecipeId", "Text", "UserId" },
                values: new object[,]
                {
                    { 14, new DateTime(2025, 4, 22, 18, 1, 10, 0, DateTimeKind.Utc), "Stefan", "92.44.102.11", false, null, 7, "Brände mjölken som vanligt...", null },
                    { 15, new DateTime(2025, 4, 22, 11, 11, 45, 0, DateTimeKind.Utc), "Anna-Karin Ingvarsson", "91.22.101.13", false, 11, 7, "Använder du färsk eller riven mozzarella?", null },
                    { 16, new DateTime(2025, 4, 22, 13, 42, 8, 0, DateTimeKind.Utc), "Lasse från Lomma", "83.233.122.199", false, null, 7, "Gjorde den här lasagnen till söndagsmiddag med familjen – alla blev helt tysta när de åt, vilket ALDRIG händer annars. Jag bytte ut hälften av köttfärsen mot linser, smög i lite chili, och körde en extra långsam bechamel med muskot. Tio av tio, kommer laga igen!", null },
                    { 17, new DateTime(2025, 4, 22, 14, 18, 59, 0, DateTimeKind.Utc), "Matvraket92", "188.114.199.201", false, null, 7, "Min katt åt upp en bit jag tappade på golvet och spann i 20 minuter efteråt. Det är betyg nog för mig.", null },
                    { 18, new DateTime(2025, 4, 22, 15, 19, 5, 0, DateTimeKind.Utc), "maximus", "185.212.44.44", false, 17, 7, "Tolkar det som 6 av 5 stjärnor", "769adaa3-8848-48e2-8a6b-cbe6d977e643" }
                });

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 9,
                column: "Url",
                value: "lasagna_done.png");

            migrationBuilder.InsertData(
                table: "RecipeTags",
                columns: new[] { "Id", "TagName" },
                values: new object[,]
                {
                    { 7, "Vegetariskt" },
                    { 8, "Veganskt" },
                    { 9, "Snabbt & enkelt" },
                    { 10, "Billigt" },
                    { 11, "Lyxigt" },
                    { 12, "Italienskt" },
                    { 13, "Stark mat" },
                    { 14, "Barnvänligt" },
                    { 15, "Middag" },
                    { 16, "Grillat" },
                    { 17, "Picknick" },
                    { 18, "Sockerfritt" },
                    { 19, "Pasta" }
                });

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "Text",
                value: "Hacka lök, morot, selleri och vitlök så fint du kan. Hetta upp olivolja i en stor stekpanna eller kastrull och fräs grönsakerna på medelvärme tills de blir mjuka och glansiga, cirka 5–7 minuter. Rör om då och då så att inget bränns vid.");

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
                column: "Text",
                value: "Häll i krossade tomater tillsammans med lagerblad, salt och peppar. Sänk värmen och låt såsen småputtra utan lock i minst 20 minuter, gärna längre om du har tid, så att smakerna får utvecklas ordentligt. Rör om då och då och tillsätt lite vatten om såsen blir för tjock.");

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
                column: "Text",
                value: "Tillsätt mjölken lite i taget under konstant vispning för att undvika klumpar. Fortsätt vispa medan såsen sjuder på låg värme tills den tjocknar till en krämig konsistens, vilket brukar ta cirka 5–10 minuter. Ha tålamod – det är värt det.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 37,
                column: "Text",
                value: "Börja med ett tunt lager köttfärssås i botten av en ugnsform för att undvika att pastan fastnar. Fortsätt med ett lager lasagneplattor, sedan ett lager béchamelsås, och upprepa tills alla ingredienser är slut. Avsluta med ett generöst lager béchamelsås och toppa med rikligt med riven ost, gärna en blandning av mozzarella och parmesan för extra smak och gratinering.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "lasagna_done.png");

            migrationBuilder.InsertData(
                table: "RecipeRecipeTag",
                columns: new[] { "Id", "RecipeId", "RecipeTagId" },
                values: new object[,]
                {
                    { 10, 7, 11 },
                    { 11, 7, 12 },
                    { 12, 7, 15 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RecipeRecipeTag",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RecipeRecipeTag",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RecipeRecipeTag",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RecipeTags",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 9,
                column: "Url",
                value: "lasagna_done.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 31,
                column: "Text",
                value: "Hacka lök, morot, selleri och vitlök fint. Fräs i olivolja tills det mjuknar.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "lasagna_meat.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 33,
                column: "Text",
                value: "Häll i krossade tomater, lagerblad, salt och peppar. Låt småputtra i minst 20 minuter.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "lasagna_butter.jpg");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 35,
                column: "Text",
                value: "Tillsätt mjölken successivt under vispning. Låt sjuda tills såsen tjocknat.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 37,
                column: "Text",
                value: "Varva köttfärssås, béchamelsås och lasagneplattor i en ugnsform. Avsluta med sås och riven ost.");

            migrationBuilder.UpdateData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "lasagna_done.jpg");
        }
    }
}
