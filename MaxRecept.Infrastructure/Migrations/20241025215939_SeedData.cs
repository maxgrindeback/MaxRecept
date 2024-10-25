using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaxRecept.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "Recipes",
                columns: new[] { "Id", "CreatedByUserId", "CreatedDate", "Description", "ModifiedDate", "Name", "Servings" },
                values: new object[,]
                {
                    { 1, "0e3b01fe-785b-4bdf-87de-eed53db33811", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5819), "Quick and easy scrambled eggs for breakfast.", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5856), "Scrambled Eggs", 2 },
                    { 2, "0e3b01fe-785b-4bdf-87de-eed53db33811", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5912), "A classic Italian pasta dish with creamy sauce.", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5914), "Pasta Carbonara", 1 },
                    { 3, "0e3b01fe-785b-4bdf-87de-eed53db33811", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5928), "Classic tomato sauce for pizza and pasta.", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5930), "Tomato Sauce", 2 },
                    { 4, "0e3b01fe-785b-4bdf-87de-eed53db33811", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5946), "Homemade pizza dough.", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(5947), "Pizza Dough", 2 },
                    { 5, "0e3b01fe-785b-4bdf-87de-eed53db33811", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(6007), "Homemade pizza with tomato sauce and cheese topping.", new DateTime(2024, 10, 25, 23, 59, 39, 169, DateTimeKind.Local).AddTicks(6009), "Pizza", 2 }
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
                    { 8, 5, "pizza.jfif" }
                });

            migrationBuilder.InsertData(
                table: "Instructions",
                columns: new[] { "Id", "RecipeId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "Id", "IngredientId", "Quantity", "RecipeId", "RecipeIngredientType", "UnitId" },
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
                columns: new[] { "Id", "Quantity", "RecipeId", "RecipeIngredientType", "UnitId", "UsedRecipeId" },
                values: new object[,]
                {
                    { 24, 1.0, 5, "RecipeAsIngredient", 1, 3 },
                    { 25, 1.0, 5, "RecipeAsIngredient", 6, 4 }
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
                    { 22, "", 5, 5, "Bake in the preheated oven for 1520 minutes or until crust is golden and cheese is melted." }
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
                    { 25, 23, 21 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Image",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "RecipeIngredients",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "StepRecipeIngredient",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Steps",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Units",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Instructions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Instructions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Instructions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Instructions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
