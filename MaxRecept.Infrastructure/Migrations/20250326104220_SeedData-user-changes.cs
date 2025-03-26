using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDatauserchanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "769adaa3-8848-48e2-8a6b-cbe6d977e643", 0, "5c8279b9-b0db-4b2c-a21e-043aa59fa744", "max.grindeback1@outlook.com", false, true, null, "MAX.GRINDEBACK1@OUTLOOK.COM", "MAXIMUS", "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==", null, false, "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ", false, "maximus" });

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e643");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e643");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e643");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e643");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "769adaa3-8848-48e2-8a6b-cbe6d977e643");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e644");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e644");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e644");

            migrationBuilder.UpdateData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedByUserId",
                value: "769adaa3-8848-48e2-8a6b-cbe6d977e644");
        }
    }
}
