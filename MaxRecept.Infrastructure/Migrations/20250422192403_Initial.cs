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
                name: "IngredientCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngredientCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecipeTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TagName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeTags", x => x.Id);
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
                    CreatedDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Servings = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ActiveMinutes = table.Column<int>(type: "int", nullable: false),
                    TotalMinutes = table.Column<int>(type: "int", nullable: false)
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
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IngredientCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingredients_IngredientCategories_IngredientCategoryId",
                        column: x => x.IngredientCategoryId,
                        principalTable: "IngredientCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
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
                name: "Ratings",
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
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratings_Recipes_RecipeId",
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
                name: "RecipeNotes",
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
                    table.PrimaryKey("PK_RecipeNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeNotes_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RecipeNotes_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeRecipeTag",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
                    RecipeTagId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeRecipeTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeRecipeTag_RecipeTags_RecipeTagId",
                        column: x => x.RecipeTagId,
                        principalTable: "RecipeTags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipeRecipeTag_Recipes_RecipeId",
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
                values: new object[,]
                {
                    { "769adaa3-8848-48e2-8a6b-cbe6d977e643", 0, "5c8279b9-b0db-4b2c-a21e-043aa59fa744", "max.grindeback1@outlook.com", false, true, null, "MAX.GRINDEBACK1@OUTLOOK.COM", "MAXIMUS", "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==", null, false, "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ", false, "maximus" },
                    { "769adaa3-8848-48e2-8a6b-cbe6d977e644", 0, "5c8279b9-b0db-4b2c-a21e-043aa59fa744", "max.grindeback@outlook.com", false, true, null, "MAX.GRINDEBACK@OUTLOOK.COM", "MAX.GRINDEBACK@OUTLOOK.COM", "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==", null, false, "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ", false, "max.grindeback@outlook.com" }
                });

            migrationBuilder.InsertData(
                table: "IngredientCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Mejeri" },
                    { 2, "Kött" },
                    { 3, "Kryddor" },
                    { 4, "Grönsaker" },
                    { 5, "Övrigt" }
                });

            migrationBuilder.InsertData(
                table: "RecipeTags",
                columns: new[] { "Id", "TagName" },
                values: new object[,]
                {
                    { 1, "Fredagsmys" },
                    { 2, "Laktosfritt" },
                    { 3, "Glutenfritt" },
                    { 4, "Lunch" },
                    { 5, "Julmat" },
                    { 6, "Frukost" }
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "ConversionFactor", "Name", "Type" },
                values: new object[,]
                {
                    { 1, 0.23999999999999999, "kopp", 1 },
                    { 2, 0.014999999999999999, "msk", 1 },
                    { 3, 0.0050000000000000001, "tsk", 1 },
                    { 4, 0.0, "skiva", 2 },
                    { 5, 0.0, "nypa", 2 },
                    { 6, 0.0, "st", 2 },
                    { 7, 0.001, "krm", 1 },
                    { 8, 0.10000000000000001, "dl", 1 },
                    { 9, 1.0, "l", 1 },
                    { 10, 1.0, "g", 0 },
                    { 11, 1000.0, "kg", 0 }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "IngredientCategoryId", "Name" },
                values: new object[,]
                {
                    { 1, 5, "pasta" },
                    { 2, 1, "ägg" },
                    { 3, 1, "ost" },
                    { 4, 2, "bacon" },
                    { 5, 1, "smör" },
                    { 6, 3, "salt" },
                    { 7, 3, "svartpeppar" },
                    { 8, 4, "tomater" },
                    { 9, 5, "olivolja" },
                    { 10, 4, "vitlök" },
                    { 11, 3, "torkad basilika" },
                    { 12, 3, "torkad oregano" },
                    { 13, 5, "mjöl" },
                    { 14, 5, "vatten" },
                    { 15, 5, "jäst" },
                    { 16, 5, "socker" },
                    { 17, 2, "kycklingfilé" },
                    { 18, 2, "nötfärs" },
                    { 19, 1, "vispgrädde" },
                    { 20, 1, "parmesan" },
                    { 21, 3, "chiliflakes" },
                    { 22, 3, "paprikapulver" },
                    { 23, 4, "gul lök" },
                    { 24, 4, "röd paprika" },
                    { 25, 5, "sojasås" },
                    { 26, 5, "ris" },
                    { 27, 5, "lasagneplattor" },
                    { 28, 1, "mjölk" },
                    { 29, 3, "muskotnöt" },
                    { 30, 3, "lagerblad" },
                    { 31, 4, "morot" },
                    { 32, 4, "selleri" },
                    { 33, 4, "krossade tomater" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "ActiveMinutes", "CreatedByUserId", "CreatedDateUtc", "Description", "ModifiedDateUtc", "Name", "Servings", "TotalMinutes" },
                values: new object[,]
                {
                    { 1, 20, "769adaa3-8848-48e2-8a6b-cbe6d977e643", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Quick and easy scrambled eggs for breakfast.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Scrambled Eggs", 2, 20 },
                    { 2, 15, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "A classic Italian pasta dish with creamy sauce.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pasta Carbonara", 1, 15 },
                    { 3, 120, "769adaa3-8848-48e2-8a6b-cbe6d977e643", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Classic tomato sauce for pizza and pasta.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Tomato Sauce", 2, 120 },
                    { 4, 30, "769adaa3-8848-48e2-8a6b-cbe6d977e643", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Homemade pizza dough.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pizza Dough", 2, 120 },
                    { 5, 40, "769adaa3-8848-48e2-8a6b-cbe6d977e643", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Homemade pizza with tomato sauce and cheese topping.", new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864), "Pizza", 2, 40 },
                    { 6, 60, "769adaa3-8848-48e2-8a6b-cbe6d977e644", new DateTime(2025, 3, 24, 15, 0, 0, 0, DateTimeKind.Local), "Two quick and delicious appetizers perfect for any occasion.", new DateTime(2025, 3, 24, 15, 0, 0, 0, DateTimeKind.Local), "Bruschetta & Garlic Bread", 2, 60 },
                    { 7, 60, "769adaa3-8848-48e2-8a6b-cbe6d977e643", new DateTime(2025, 4, 21, 12, 0, 0, 0, DateTimeKind.Utc), "En klassisk italiensk lasagne med köttfärssås, béchamelsås och gratinerad ost. Perfekt till helgmiddag. Går utmärkt att både värma i micron och att lägga i frysen.", new DateTime(2025, 4, 21, 12, 0, 0, 0, DateTimeKind.Utc), "Klassisk Lasagne", 4, 90 }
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
                    { 9, new DateTime(2025, 3, 26, 15, 12, 44, 0, DateTimeKind.Utc), "Carl Åkersson", "185.212.45.98", false, null, 6, "Woooow det var såå gott", null },
                    { 10, new DateTime(2025, 4, 21, 18, 22, 12, 0, DateTimeKind.Utc), "Anonym", "82.101.45.88", false, null, 7, "Tog lite extra ost på toppen. Blev så sjukt gott!", null },
                    { 11, new DateTime(2025, 4, 21, 18, 30, 40, 0, DateTimeKind.Utc), "maximus", "185.212.44.44", false, 10, 7, "Ost är aldrig fel! Jag brukar också köra med mozzarella ibland.", "769adaa3-8848-48e2-8a6b-cbe6d977e643" },
                    { 12, new DateTime(2025, 4, 21, 18, 35, 21, 0, DateTimeKind.Utc), "max.grindeback@outlook.com", "185.212.11.33", false, null, 7, "Béchamelen blev lite rinnig för mig, tror jag kokade den för lite 😅", "769adaa3-8848-48e2-8a6b-cbe6d977e644" },
                    { 13, new DateTime(2025, 4, 21, 18, 36, 12, 0, DateTimeKind.Utc), "Anonym", "92.44.102.10", false, 12, 7, "Kanske behövde du mer mjöl? Eller mindre mjölk?", null }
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
                    { 9, 7, "lasagna_done.jpg" }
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
                    { 7, 6, "Garlic Bread" },
                    { 8, 7, "Köttfärssås" },
                    { 9, 7, "Béchamelsås" },
                    { 10, 7, "Montering & Gratinering" }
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
                    { 7, 6, "Garlic bread" },
                    { 8, 7, "Köttfärssås" },
                    { 9, 7, "Béchamelsås" },
                    { 10, 7, "Montering" }
                });

            migrationBuilder.InsertData(
                table: "RecipeRecipeTag",
                columns: new[] { "Id", "RecipeId", "RecipeTagId" },
                values: new object[,]
                {
                    { 1, 1, 4 },
                    { 2, 1, 6 },
                    { 3, 1, 3 },
                    { 4, 4, 1 },
                    { 5, 4, 2 },
                    { 6, 4, 3 },
                    { 7, 4, 4 },
                    { 8, 4, 5 },
                    { 9, 4, 6 }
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
                    { 34, 3, 1.0, 7, "IngredientAsIngredient", 1 },
                    { 35, 18, 400.0, 8, "IngredientAsIngredient", 10 },
                    { 36, 23, 1.0, 8, "IngredientAsIngredient", 6 },
                    { 37, 31, 1.0, 8, "IngredientAsIngredient", 6 },
                    { 38, 32, 1.0, 8, "IngredientAsIngredient", 6 },
                    { 39, 10, 2.0, 8, "IngredientAsIngredient", 6 },
                    { 40, 33, 400.0, 8, "IngredientAsIngredient", 10 },
                    { 41, 6, 1.0, 8, "IngredientAsIngredient", 3 },
                    { 42, 7, 1.0, 8, "IngredientAsIngredient", 3 },
                    { 43, 30, 1.0, 8, "IngredientAsIngredient", 6 },
                    { 44, 5, 50.0, 9, "IngredientAsIngredient", 10 },
                    { 45, 13, 2.0, 9, "IngredientAsIngredient", 2 },
                    { 46, 28, 5.0, 9, "IngredientAsIngredient", 8 },
                    { 47, 29, 0.5, 9, "IngredientAsIngredient", 3 },
                    { 48, 27, 12.0, 10, "IngredientAsIngredient", 6 },
                    { 49, 3, 2.0, 10, "IngredientAsIngredient", 8 }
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
                    { 30, "", 7, 4, "Bake in the oven at 180°C for 10 minutes or until golden and crispy." },
                    { 31, "lasagna_vegprep.jpg", 8, 1, "Hacka lök, morot, selleri och vitlök fint. Fräs i olivolja tills det mjuknar." },
                    { 32, "lasagna_meat.jpg", 8, 2, "Tillsätt köttfärs och bryn tills den får färg." },
                    { 33, "lasagna_sauce.jpg", 8, 3, "Häll i krossade tomater, lagerblad, salt och peppar. Låt småputtra i minst 20 minuter." },
                    { 34, "lasagna_butter.jpg", 9, 1, "Smält smör i en kastrull. Tillsätt mjölet och vispa till en slät pasta." },
                    { 35, "lasagna_milk.jpg", 9, 2, "Tillsätt mjölken successivt under vispning. Låt sjuda tills såsen tjocknat." },
                    { 36, "", 9, 3, "Krydda med muskot, salt och peppar. Ställ åt sidan." },
                    { 37, "lasagna_layers.jpg", 10, 1, "Varva köttfärssås, béchamelsås och lasagneplattor i en ugnsform. Avsluta med sås och riven ost." },
                    { 38, "lasagna_done.jpg", 10, 2, "Grädda i mitten av ugnen på 200°C i ca 30 minuter. Låt svalna 10 minuter innan servering." }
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
                    { 34, 34, 29 },
                    { 35, 36, 31 },
                    { 36, 37, 31 },
                    { 37, 38, 31 },
                    { 38, 39, 31 },
                    { 39, 35, 32 },
                    { 40, 40, 33 },
                    { 41, 41, 33 },
                    { 42, 42, 33 },
                    { 43, 43, 33 },
                    { 44, 44, 34 },
                    { 45, 45, 34 },
                    { 46, 46, 35 },
                    { 47, 47, 36 },
                    { 48, 41, 36 },
                    { 49, 42, 36 },
                    { 50, 27, 37 },
                    { 51, 49, 37 }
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
                name: "IX_Comments_RecipeId",
                table: "Comments",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Image_RecipeId",
                table: "Image",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_IngredientCategoryId",
                table: "Ingredients",
                column: "IngredientCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructions_RecipeId",
                table: "Instructions",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_RecipeId",
                table: "Ratings",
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
                name: "IX_RecipeNotes_RecipeId",
                table: "RecipeNotes",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeNotes_UserId",
                table: "RecipeNotes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeRecipeTag_RecipeId",
                table: "RecipeRecipeTag",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeRecipeTag_RecipeTagId",
                table: "RecipeRecipeTag",
                column: "RecipeTagId");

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
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Image");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "RecipeIngredients");

            migrationBuilder.DropTable(
                name: "RecipeNotes");

            migrationBuilder.DropTable(
                name: "RecipeRecipeTag");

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
                name: "RecipeTags");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.DropTable(
                name: "IngredientCategories");

            migrationBuilder.DropTable(
                name: "Instructions");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
