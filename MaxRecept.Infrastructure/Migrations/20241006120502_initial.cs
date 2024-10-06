using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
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
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Servings = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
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
                    RecipeId = table.Column<int>(type: "int", nullable: false)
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
                name: "RecipeIngredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipeId = table.Column<int>(type: "int", nullable: false),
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
                        name: "FK_RecipeIngredients_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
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
                name: "Steps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StepNumber = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    InstructionId = table.Column<int>(type: "int", nullable: false)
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
                table: "Ingredients",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { -16, "sugar" },
                    { -15, "yeast" },
                    { -14, "water" },
                    { -13, "flour" },
                    { -12, "dried oregano" },
                    { -11, "dried basil" },
                    { -10, "garlic" },
                    { -9, "olive oil" },
                    { -8, "tomatoes" },
                    { -7, "pepper" },
                    { -6, "salt" },
                    { -5, "butter" },
                    { -4, "bacon" },
                    { -3, "cheese" },
                    { -2, "egg" },
                    { -1, "pasta" }
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "CreatedDate", "Description", "ModifiedDate", "Name", "Servings" },
                values: new object[,]
                {
                    { -5, new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3872), "Homemade pizza with tomato sauce and cheese topping.", new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3873), "Pizza", 2 },
                    { -4, new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3856), "Homemade pizza dough.", new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3857), "Pizza Dough", 2 },
                    { -3, new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3838), "Classic tomato sauce for pizza and pasta.", new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3839), "Tomato Sauce", 2 },
                    { -2, new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3820), "A classic Italian pasta dish with creamy sauce.", new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3822), "Pasta Carbonara", 1 },
                    { -1, new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3756), "Quick and easy scrambled eggs for breakfast.", new DateTime(2024, 10, 6, 14, 5, 2, 12, DateTimeKind.Local).AddTicks(3797), "Scrambled Eggs", 2 }
                });

            migrationBuilder.InsertData(
                table: "Units",
                columns: new[] { "Id", "ConversionFactor", "Name", "Type" },
                values: new object[,]
                {
                    { -6, 0.0, "pcs", 2 },
                    { -5, 0.0, "pinch", 2 },
                    { -4, 0.0, "slice", 2 },
                    { -3, 0.0050000000000000001, "teaspoon", 1 },
                    { -2, 0.014999999999999999, "tablespoon", 1 },
                    { -1, 0.0, "cup", 1 }
                });

            migrationBuilder.InsertData(
                table: "Image",
                columns: new[] { "Id", "RecipeId", "Url" },
                values: new object[,]
                {
                    { -8, -5, "pizza.jfif" },
                    { -7, -4, "pizzaadoucg.jpg" },
                    { -6, -3, "tomatosauce.jpg" },
                    { -5, -2, "carbonara.jfif" },
                    { -4, -2, "carb.png" },
                    { -3, -1, "egssbread.jpeg" },
                    { -2, -1, "scrambledeggs.jpg" },
                    { -1, -1, "scrambledeggsyummy.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Instructions",
                columns: new[] { "Id", "RecipeId" },
                values: new object[,]
                {
                    { -5, -5 },
                    { -4, -4 },
                    { -3, -3 },
                    { -2, -2 },
                    { -1, -1 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "Quantity", "RecipeId", "RecipeIngredientType", "UnitId", "UsedRecipeId" },
                values: new object[,]
                {
                    { -25, 1.0, -5, "RecipeAsIngredient", -6, -4 },
                    { -24, 1.0, -5, "RecipeAsIngredient", -1, -3 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "IngredientId", "Quantity", "RecipeId", "RecipeIngredientType", "UnitId" },
                values: new object[,]
                {
                    { -23, -3, 2.0, -5, "IngredientAsIngredient", -1 },
                    { -22, -9, 2.0, -4, "IngredientAsIngredient", -2 },
                    { -21, -6, 1.0, -4, "IngredientAsIngredient", -3 },
                    { -20, -16, 1.0, -4, "IngredientAsIngredient", -3 },
                    { -19, -15, 1.0, -4, "IngredientAsIngredient", -2 },
                    { -18, -14, 1.0, -4, "IngredientAsIngredient", -1 },
                    { -17, -13, 2.0, -4, "IngredientAsIngredient", -1 },
                    { -16, -12, 1.0, -3, "IngredientAsIngredient", -3 },
                    { -15, -11, 1.0, -3, "IngredientAsIngredient", -3 },
                    { -14, -16, 1.0, -3, "IngredientAsIngredient", -3 },
                    { -13, -6, 1.0, -3, "IngredientAsIngredient", -3 },
                    { -12, -10, 3.0, -3, "IngredientAsIngredient", -6 },
                    { -11, -9, 2.0, -3, "IngredientAsIngredient", -2 },
                    { -10, -8, 2.0, -3, "IngredientAsIngredient", -1 },
                    { -9, -2, 1.0, -2, "IngredientAsIngredient", -6 },
                    { -8, -7, 1.0, -2, "IngredientAsIngredient", -5 },
                    { -7, -4, 4.0, -2, "IngredientAsIngredient", -4 },
                    { -6, -3, 3.0, -2, "IngredientAsIngredient", -2 },
                    { -5, -1, 2.0, -2, "IngredientAsIngredient", -1 },
                    { -4, -7, 1.0, -1, "IngredientAsIngredient", -5 },
                    { -3, -6, 1.0, -1, "IngredientAsIngredient", -5 },
                    { -2, -5, 1.0, -1, "IngredientAsIngredient", -2 },
                    { -1, -2, 4.0, -1, "IngredientAsIngredient", -6 }
                });

            migrationBuilder.InsertData(
                table: "Steps",
                columns: new[] { "Id", "InstructionId", "StepNumber", "Text" },
                values: new object[,]
                {
                    { -22, -5, 5, "Bake in the preheated oven for 15-20 minutes or until crust is golden and cheese is melted." },
                    { -21, -5, 4, "Sprinkle cheese over the sauce." },
                    { -20, -5, 3, "Spread the tomato sauce evenly over the dough." },
                    { -19, -5, 2, "Roll out the pizza dough into a round shape." },
                    { -18, -5, 1, "Preheat the oven to 450°F." },
                    { -17, -4, 4, "Place the dough in a lightly oiled bowl, cover with a damp cloth, and let it rise for about 1 hour or until doubled in size." },
                    { -16, -4, 3, "Mix until the dough comes together. Knead the dough on a floured surface until smooth." },
                    { -15, -4, 2, "In a large bowl, mix flour and salt. Make a well in the center and pour in the yeast mixture and olive oil." },
                    { -14, -4, 1, "In a bowl, combine warm water, yeast, and sugar. Let it sit for 5-10 minutes until frothy." },
                    { -13, -3, 4, "Simmer for 30-45 minutes, stirring occasionally." },
                    { -12, -3, 3, "Add tomatoes, salt, sugar, dried basil, and dried oregano." },
                    { -11, -3, 2, "Add garlic and sauté until fragrant." },
                    { -10, -3, 1, "Heat olive oil in a saucepan over medium heat." },
                    { -9, -2, 4, "Mix cooked pasta with the egg mixture, adding bacon and black pepper." },
                    { -8, -2, 3, "Cook bacon in a pan until crispy." },
                    { -7, -2, 2, "In a bowl, whisk eggs and grated cheese together." },
                    { -6, -2, 1, "Cook the pasta according to package instructions." },
                    { -5, -1, 5, "Season with salt and pepper to taste." },
                    { -4, -1, 4, "Pour the eggs into the pan and cook, stirring gently." },
                    { -3, -1, 3, "Heat a pan over medium heat and melt butter." },
                    { -2, -1, 2, "Whisk the eggs until well combined." },
                    { -1, -1, 1, "Crack the eggs into a bowl." }
                });

            migrationBuilder.InsertData(
                table: "StepRecipeIngredient",
                columns: new[] { "Id", "RecipeIngredientId", "StepId" },
                values: new object[,]
                {
                    { -25, -23, -21 },
                    { -24, -24, -20 },
                    { -23, -25, -19 },
                    { -22, -22, -15 },
                    { -21, -21, -15 },
                    { -20, -17, -15 },
                    { -19, -20, -14 },
                    { -18, -19, -14 },
                    { -17, -18, -14 },
                    { -16, -16, -12 },
                    { -15, -15, -12 },
                    { -14, -14, -12 },
                    { -13, -13, -12 },
                    { -12, -10, -12 },
                    { -11, -12, -11 },
                    { -10, -11, -10 },
                    { -9, -8, -9 },
                    { -8, -7, -8 },
                    { -7, -6, -7 },
                    { -6, -9, -7 },
                    { -5, -5, -6 },
                    { -4, -4, -5 },
                    { -3, -3, -5 },
                    { -2, -2, -3 },
                    { -1, -1, -1 }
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
                column: "RecipeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_IngredientId",
                table: "RecipeIngredients",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_RecipeId",
                table: "RecipeIngredients",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_UnitId",
                table: "RecipeIngredients",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_UsedRecipeId",
                table: "RecipeIngredients",
                column: "UsedRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_StepRecipeIngredient_StepId",
                table: "StepRecipeIngredient",
                column: "StepId");

            migrationBuilder.CreateIndex(
                name: "IX_Steps_InstructionId",
                table: "Steps",
                column: "InstructionId");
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
                name: "RecipeIngredients");

            migrationBuilder.DropTable(
                name: "StepRecipeIngredient");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "Steps");

            migrationBuilder.DropTable(
                name: "Instructions");

            migrationBuilder.DropTable(
                name: "Recipes");
        }
    }
}
