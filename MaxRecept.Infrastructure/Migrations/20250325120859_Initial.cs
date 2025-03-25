using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ConversionFactor = table.Column<double>(type: "float", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Servings = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recipes_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Image",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Image", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Image_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Instructions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Instructions_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rating",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rating", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rating_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeIngredientSets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredientSets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeIngredientSets_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeNote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeNote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeNote_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeNote_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRecipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRecipes_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRecipes_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Steps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepNumber = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InstructionId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Steps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Steps_Instructions_InstructionId",
                        column: x => x.InstructionId,
                        principalTable: "Instructions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeIngredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeIngredientSetId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<double>(type: "float", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: false),
                    RecipeIngredientType = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: true),
                    UsedRecipeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_RecipeIngredientSets_RecipeIngredientSetId",
                        column: x => x.RecipeIngredientSetId,
                        principalTable: "RecipeIngredientSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Recipes_UsedRecipeId",
                        column: x => x.UsedRecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StepRecipeIngredient",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepId = table.Column<int>(type: "int", nullable: false),
                    RecipeIngredientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StepRecipeIngredient", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StepRecipeIngredient_Steps_StepId",
                        column: x => x.StepId,
                        principalTable: "Steps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "769adaa3-8848-48e2-8a6b-cbe6d977e644", 0, "5c8279b9-b0db-4b2c-a21e-043aa59fa744", "max.grindeback@outlook.com", false, true, null, "MAX.GRINDEBACK@OUTLOOK.COM", "MAX.GRINDEBACK@OUTLOOK.COM", "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==", null, false, "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ", false, "max.grindeback@outlook.com" });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "pasta" },
                    { 2, "egg" },
                    { 3, "cheese" },
                    { 4, "bacon" },
                    { 5, "butter" },
                    { 6, "salt" },
                    { 7, "pepper" },
                    { 8, "tomatoes" },
                    { 9, "olive oil" },
                    { 10, "garlic" },
                    { 11, "dried basil" },
                    { 12, "dried oregano" },
                    { 13, "flour" },
                    { 14, "water" },
                    { 15, "yeast" },
                    { 16, "sugar" }
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "ConversionFactor", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 0.23999999999999999, "cup", 1 },
                    { 2, 0.014999999999999999, "tablespoon", 1 },
                    { 3, 0.0050000000000000001, "teaspoon", 1 },
                    { 4, 0.0, "slice", 2 },
                    { 5, 0.0, "pinch", 2 },
                    { 6, 0.0, "pcs", 2 }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "CreatedByUserId", "CreatedDate", "Description", "ModifiedDate", "Name", "Servings" },
                values: new object[,]
                {
                    { 1, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Quick and easy scrambled eggs for breakfast.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Scrambled Eggs", 2 },
                    { 2, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "A classic Italian pasta dish with creamy sauce.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pasta Carbonara", 1 },
                    { 3, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Classic tomato sauce for pizza and pasta.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Tomato Sauce", 2 },
                    { 4, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Homemade pizza dough.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pizza Dough", 2 },
                    { 5, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Homemade pizza with tomato sauce and cheese topping.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pizza", 2 },
                    { 6, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 24, 15, 0, 0, 0, DateTimeKind.Local), "Two quick and delicious appetizers perfect for any occasion.", new DateTime(2025, 3, 24, 15, 0, 0, 0, DateTimeKind.Local), "Bruschetta & Garlic Bread", 2 }
                });

            migrationBuilder.InsertData(
                table: "Image",
                columns: new[] { "Id", "RecipeId", "Url" },
                values: new object[,]
                {
                    { 1, 1, "scrambledeggsyummy.jpg" },
                    { 2, 1, "scrambledeggs.jpg" },
                    { 3, 1, "egssbread.jpeg" },
                    { 4, 2, "carb.png" },
                    { 5, 2, "carbonara.jfif" },
                    { 6, 3, "tomatosauce.jpg" },
                    { 7, 4, "pizzaadoucg.jpg" },
                    { 8, 5, "pizza.jfif" },
                    { 9, 6, "pizza.jfif" }
                });

            migrationBuilder.InsertData(
                table: "Instructions",
                columns: new[] { "Id", "RecipeId", "Title" },
                values: new object[,]
                {
                    { 1, 1, "" },
                    { 2, 2, "" },
                    { 3, 3, "" },
                    { 4, 4, "" },
                    { 5, 5, "" },
                    { 6, 6, "Bruschetta" },
                    { 7, 6, "Garlic Bread" }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredientSets",
                columns: new[] { "Id", "RecipeId", "Title" },
                values: new object[,]
                {
                    { 1, 1, "" },
                    { 2, 2, "" },
                    { 3, 3, "" },
                    { 4, 4, "" },
                    { 5, 5, "" },
                    { 6, 6, "Bruschetta" },
                    { 7, 6, "Garlic bread" }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "IngredientId", "Quantity", "RecipeIngredientSetId", "RecipeIngredientType", "UnitId" },
                values: new object[,]
                {
                    { 1, 2, 4.0, 1, "IngredientAsIngredient", 6 },
                    { 2, 5, 1.0, 1, "IngredientAsIngredient", 2 },
                    { 3, 6, 1.0, 1, "IngredientAsIngredient", 5 },
                    { 4, 7, 1.0, 1, "IngredientAsIngredient", 5 },
                    { 5, 1, 2.0, 2, "IngredientAsIngredient", 1 },
                    { 6, 3, 3.0, 2, "IngredientAsIngredient", 2 },
                    { 7, 4, 4.0, 2, "IngredientAsIngredient", 4 },
                    { 8, 7, 1.0, 2, "IngredientAsIngredient", 5 },
                    { 9, 2, 1.0, 2, "IngredientAsIngredient", 6 },
                    { 10, 8, 2.0, 3, "IngredientAsIngredient", 1 },
                    { 11, 9, 2.0, 3, "IngredientAsIngredient", 2 },
                    { 12, 10, 3.0, 3, "IngredientAsIngredient", 6 },
                    { 13, 6, 1.0, 3, "IngredientAsIngredient", 3 },
                    { 14, 16, 1.0, 3, "IngredientAsIngredient", 3 },
                    { 15, 11, 1.0, 3, "IngredientAsIngredient", 3 },
                    { 16, 12, 1.0, 3, "IngredientAsIngredient", 3 },
                    { 17, 13, 2.0, 4, "IngredientAsIngredient", 1 },
                    { 18, 14, 1.0, 4, "IngredientAsIngredient", 1 },
                    { 19, 15, 1.0, 4, "IngredientAsIngredient", 2 },
                    { 20, 16, 1.0, 4, "IngredientAsIngredient", 3 },
                    { 21, 6, 1.0, 4, "IngredientAsIngredient", 3 },
                    { 22, 9, 2.0, 4, "IngredientAsIngredient", 2 },
                    { 23, 3, 2.0, 5, "IngredientAsIngredient", 1 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "Quantity", "RecipeIngredientSetId", "RecipeIngredientType", "UnitId", "UsedRecipeId" },
                values: new object[,]
                {
                    { 24, 1.0, 5, "RecipeAsIngredient", 1, 3 },
                    { 25, 1.0, 5, "RecipeAsIngredient", 6, 4 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "IngredientId", "Quantity", "RecipeIngredientSetId", "RecipeIngredientType", "UnitId" },
                values: new object[,]
                {
                    { 26, 13, 4.0, 6, "IngredientAsIngredient", 4 },
                    { 27, 8, 2.0, 6, "IngredientAsIngredient", 1 },
                    { 28, 10, 1.0, 6, "IngredientAsIngredient", 6 },
                    { 29, 9, 2.0, 6, "IngredientAsIngredient", 2 },
                    { 30, 11, 1.0, 6, "IngredientAsIngredient", 3 },
                    { 31, 13, 4.0, 7, "IngredientAsIngredient", 4 },
                    { 32, 10, 2.0, 7, "IngredientAsIngredient", 6 },
                    { 33, 5, 2.0, 7, "IngredientAsIngredient", 2 },
                    { 34, 3, 1.0, 7, "IngredientAsIngredient", 1 }
                });

            migrationBuilder.InsertData(
                table: "Steps",
                columns: new[] { "Id", "ImageUrl", "InstructionId", "StepNumber", "Text" },
                values: new object[,]
                {
                    { 1, "pizza.jfif", 1, 1, "Crack the eggs into a bowl." },
                    { 2, "carbonara.jfif", 1, 2, "Whisk the eggs until well combined." },
                    { 3, "tomatosauce.jpg", 1, 3, "Heat a pan over medium heat and melt butter." },
                    { 4, "pizzaadoucg.jpg", 1, 4, "Pour the eggs into the pan and cook, stirring gently." },
                    { 5, "carb.png", 1, 5, "Season with salt and pepper to taste." },
                    { 6, "carbonara.jfif", 2, 1, "Cook the pasta according to package instructions." },
                    { 7, "", 2, 2, "In a bowl, whisk eggs and grated cheese together." },
                    { 8, "pizzaadoucg.jpg", 2, 3, "Cook bacon in a pan until crispy." },
                    { 9, "", 2, 4, "Mix cooked pasta with the egg mixture, adding bacon and black pepper." },
                    { 10, "", 3, 1, "Heat olive oil in a saucepan over medium heat." },
                    { 11, "", 3, 2, "Add garlic and sauté until fragrant." },
                    { 12, "", 3, 3, "Add tomatoes, salt, sugar, dried basil, and dried oregano." },
                    { 13, "", 3, 4, "Simmer for 3045 minutes, stirring occasionally." },
                    { 14, "", 4, 1, "In a bowl, combine warm water, yeast, and sugar. Let it sit for 510 minutes until frothy." },
                    { 15, "", 4, 2, "In a large bowl, mix flour and salt. Make a well in the center and pour in the yeast mixture and olive oil." },
                    { 16, "", 4, 3, "Mix until the dough comes together. Knead the dough on a floured surface until smooth." },
                    { 17, "", 4, 4, "Place the dough in a lightly oiled bowl, cover with a damp cloth, and let it rise for about 1 hour or until doubled in size." },
                    { 18, "", 5, 1, "Preheat the oven to 450°F." },
                    { 19, "", 5, 2, "Roll out the pizza dough into a round shape." },
                    { 20, "", 5, 3, "Spread the tomato sauce evenly over the dough." },
                    { 21, "", 5, 4, "Sprinkle cheese over the sauce." },
                    { 22, "", 5, 5, "Bake in the preheated oven for 1520 minutes or until crust is golden and cheese is melted." },
                    { 23, "", 6, 1, "Chop the tomatoes and garlic finely." },
                    { 24, "", 6, 2, "Mix tomatoes, garlic, basil, and olive oil in a bowl." },
                    { 25, "", 6, 3, "Toast the bread slices until golden brown." },
                    { 26, "", 6, 4, "Spoon the tomato mixture onto the toasted bread and serve." },
                    { 27, "", 7, 1, "Mix softened butter with minced garlic." },
                    { 28, "", 7, 2, "Spread garlic butter on each slice of bread." },
                    { 29, "", 7, 3, "Sprinkle grated cheese on top of the bread slices." },
                    { 30, "", 7, 4, "Bake in the oven at 180°C for 10 minutes or until golden and crispy." }
                });

            migrationBuilder.InsertData(
                table: "StepRecipeIngredient",
                columns: new[] { "Id", "RecipeIngredientId", "StepId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 3 },
                    { 3, 3, 5 },
                    { 4, 4, 5 },
                    { 5, 5, 6 },
                    { 6, 9, 7 },
                    { 7, 6, 7 },
                    { 8, 7, 8 },
                    { 9, 8, 9 },
                    { 10, 11, 10 },
                    { 11, 12, 11 },
                    { 12, 10, 12 },
                    { 13, 13, 12 },
                    { 14, 14, 12 },
                    { 15, 15, 12 },
                    { 16, 16, 12 },
                    { 17, 18, 14 },
                    { 18, 19, 14 },
                    { 19, 20, 14 },
                    { 20, 17, 15 },
                    { 21, 21, 15 },
                    { 22, 22, 15 },
                    { 23, 25, 19 },
                    { 24, 24, 20 },
                    { 25, 23, 21 },
                    { 26, 27, 23 },
                    { 27, 28, 23 },
                    { 28, 30, 24 },
                    { 29, 29, 24 },
                    { 30, 26, 25 },
                    { 31, 32, 27 },
                    { 32, 33, 27 },
                    { 33, 31, 28 },
                    { 34, 34, 29 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Image_RecipeId",
                table: "Image",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructions_RecipeId",
                table: "Instructions",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_RecipeId",
                table: "Rating",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_IngredientId",
                table: "RecipeIngredients",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_RecipeIngredientSetId",
                table: "RecipeIngredients",
                column: "RecipeIngredientSetId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_UnitId",
                table: "RecipeIngredients",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_UsedRecipeId",
                table: "RecipeIngredients",
                column: "UsedRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredientSets_RecipeId",
                table: "RecipeIngredientSets",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeNote_RecipeId",
                table: "RecipeNote",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeNote_UserId",
                table: "RecipeNote",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_CreatedByUserId",
                table: "Recipes",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StepRecipeIngredient_StepId",
                table: "StepRecipeIngredient",
                column: "StepId");

            migrationBuilder.CreateIndex(
                name: "IX_Steps_InstructionId",
                table: "Steps",
                column: "InstructionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRecipes_RecipeId",
                table: "UserRecipes",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRecipes_UserId",
                table: "UserRecipes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Image");

            migrationBuilder.DropTable(
                name: "Rating");

            migrationBuilder.DropTable(
                name: "RecipeIngredients");

            migrationBuilder.DropTable(
                name: "RecipeNote");

            migrationBuilder.DropTable(
                name: "StepRecipeIngredient");

            migrationBuilder.DropTable(
                name: "UserRecipes");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "RecipeIngredientSets");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.DropTable(
                name: "Instructions");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
