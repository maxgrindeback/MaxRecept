using MaxRecept.Domain.Enums;
using MaxRecept.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.SeedData;

public static class SeedRecipes
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Create Ingredients
        var pasta = new Ingredient { Id = -1, Name = "pasta" };
        var egg = new Ingredient { Id = -2, Name = "egg" };
        var cheese = new Ingredient { Id = -3, Name = "cheese" };
        var bacon = new Ingredient { Id = -4, Name = "bacon" };
        var butter = new Ingredient { Id = -5, Name = "butter" };
        var salt = new Ingredient { Id = -6, Name = "salt" };
        var pepper = new Ingredient { Id = -7, Name = "pepper" };
        var tomatoes = new Ingredient { Id = -8, Name = "tomatoes" };
        var oliveOil = new Ingredient { Id = -9, Name = "olive oil" };
        var garlic = new Ingredient { Id = -10, Name = "garlic" };
        var driedBasil = new Ingredient { Id = -11, Name = "dried basil" };
        var driedOregano = new Ingredient { Id = -12, Name = "dried oregano" };
        var flour = new Ingredient { Id = -13, Name = "flour" };
        var water = new Ingredient { Id = -14, Name = "water" };
        var yeast = new Ingredient { Id = -15, Name = "yeast" };
        var sugar = new Ingredient { Id = -16, Name = "sugar" };

        // Create Units
        var cup = new Unit { Id = -1, Name = "cup", Type = UnitType.Volume };
        var tablespoon = new Unit { Id = -2, Name = "tablespoon", ConversionFactor = 15.0 / 1000.0, Type = UnitType.Volume };
        var teaspoon = new Unit { Id = -3, Name = "teaspoon", ConversionFactor = 5.0 / 1000.0, Type = UnitType.Volume };
        var slice = new Unit { Id = -4, Name = "slice", Type = UnitType.Other };
        var pinch = new Unit { Id = -5, Name = "pinch", Type = UnitType.Other };
        var pcs = new Unit { Id = -6, Name = "pcs", Type = UnitType.Other };

        // Create Scrambled Eggs recipe
        var scrambledEggs = new Recipe
        {
            Id = -1,
            Name = "Scrambled Eggs",
            Description = "Quick and easy scrambled eggs for breakfast.",
        };

        // Images
        var scrambledEggsImage1 = new Image { Id = -1, FileName = "scrambledeggsyummy.jpg", Content = GetImageContent("scrambledeggsyummy.jpg"), UploadDate = DateTime.Now, RecipeId = scrambledEggs.Id };
        var scrambledEggsImage2 = new Image { Id = -2, FileName = "scrambledeggs.jpg", Content = GetImageContent("scrambledeggs.jpg"), UploadDate = DateTime.Now, RecipeId = scrambledEggs.Id };
        var scrambledEggsImage3 = new Image { Id = -3, FileName = "egssbread.jpeg", Content = GetImageContent("egssbread.jpeg"), UploadDate = DateTime.Now, RecipeId = scrambledEggs.Id };

        // Create Scrambled Eggs ingredients
        var scrambledEgg = new IngredientAsIngredient { Id = -1, Quantity = 4, UnitId = pcs.Id, IngredientId = egg.Id, RecipeId = scrambledEggs.Id };
        var scrambledButter = new IngredientAsIngredient { Id = -2, Quantity = 1, UnitId = tablespoon.Id, IngredientId = butter.Id, RecipeId = scrambledEggs.Id };
        var scrambledSalt = new IngredientAsIngredient { Id = -3, Quantity = 1, UnitId = pinch.Id, IngredientId = salt.Id, RecipeId = scrambledEggs.Id };
        var scrambledPepper = new IngredientAsIngredient { Id = -4, Quantity = 1, UnitId = pinch.Id, IngredientId = pepper.Id, RecipeId = scrambledEggs.Id };

        // Create Scrambled Eggs instructions
        var scrambledEggsInstructions = new Instruction
        {
            Id = -1,
            RecipeId = scrambledEggs.Id
        };

        // Create individual steps for Scrambled Eggs instructions
        var scrambledEggsStep1 = new Step { Id = -1, Text = "Crack the eggs into a bowl.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 1 };
        var scrambledEggsStep2 = new Step { Id = -2, Text = "Whisk the eggs until well combined.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 2 };
        var scrambledEggsStep3 = new Step { Id = -3, Text = "Heat a pan over medium heat and melt butter.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 3 };
        var scrambledEggsStep4 = new Step { Id = -4, Text = "Pour the eggs into the pan and cook, stirring gently.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 4 };
        var scrambledEggsStep5 = new Step { Id = -5, Text = "Season with salt and pepper to taste.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 5 };

        var scrambledEggsStepIngredient1 = new StepRecipeIngredient { Id = -1, RecipeIngredientId = scrambledEgg.Id, StepId = scrambledEggsStep1.Id };
        var scrambledEggsStepIngredient2 = new StepRecipeIngredient { Id = -2, RecipeIngredientId = scrambledButter.Id, StepId = scrambledEggsStep3.Id };
        var scrambledEggsStepIngredient3 = new StepRecipeIngredient { Id = -3, RecipeIngredientId = scrambledSalt.Id, StepId = scrambledEggsStep5.Id };
        var scrambledEggsStepIngredient4 = new StepRecipeIngredient { Id = -4, RecipeIngredientId = scrambledPepper.Id, StepId = scrambledEggsStep5.Id };

        // Create Pasta Carbonara Recipe
        var pastaCarbonara = new Recipe
        {
            Id = -2,
            Name = "Pasta Carbonara",
            Description = "A classic Italian pasta dish with creamy sauce."
        };

        // Images
        var carbonaraImage1 = new Image { Id = -4, FileName = "carb.png", Content = GetImageContent("carb.png"), UploadDate = DateTime.Now, RecipeId = pastaCarbonara.Id };
        var carbonaraImage2 = new Image { Id = -5, FileName = "carbonara.jfif", Content = GetImageContent("carbonara.jfif"), UploadDate = DateTime.Now, RecipeId = pastaCarbonara.Id };

        // Create Pasta Carbonara ingredients
        var carbonaraPasta = new IngredientAsIngredient { Id = -5, Quantity = 2, UnitId = cup.Id, IngredientId = pasta.Id, RecipeId = pastaCarbonara.Id };
        var carbonaraCheese = new IngredientAsIngredient { Id = -6, Quantity = 3, UnitId = tablespoon.Id, IngredientId = cheese.Id, RecipeId = pastaCarbonara.Id };
        var carbonaraBacon = new IngredientAsIngredient { Id = -7, Quantity = 4, UnitId = slice.Id, IngredientId = bacon.Id, RecipeId = pastaCarbonara.Id };
        var carbonaraPepper = new IngredientAsIngredient { Id = -8, Quantity = 1, UnitId = pinch.Id, IngredientId = pepper.Id, RecipeId = pastaCarbonara.Id };
        var carbonaraEgg = new IngredientAsIngredient { Id = -9, Quantity = 1, UnitId = pcs.Id, IngredientId = egg.Id, RecipeId = pastaCarbonara.Id };

        // Create Pasta Carbonara instructions
        var carbonaraInstructions = new Instruction
        {
            Id = -2,
            RecipeId = pastaCarbonara.Id
        };

        // Create individual steps for Pasta Carbonara instructions
        var carbonaraStep1 = new Step { Id = -6, Text = "Cook the pasta according to package instructions.", InstructionId = carbonaraInstructions.Id, StepNumber = 1 };
        var carbonaraStep2 = new Step { Id = -7, Text = "In a bowl, whisk eggs and grated cheese together.", InstructionId = carbonaraInstructions.Id, StepNumber = 2 };
        var carbonaraStep3 = new Step { Id = -8, Text = "Cook bacon in a pan until crispy.", InstructionId = carbonaraInstructions.Id, StepNumber = 3 };
        var carbonaraStep4 = new Step { Id = -9, Text = "Mix cooked pasta with the egg mixture, adding bacon and black pepper.", InstructionId = carbonaraInstructions.Id, StepNumber = 4 };

        var carbonaraStepIngredient1 = new StepRecipeIngredient { Id = -5, RecipeIngredientId = carbonaraPasta.Id, StepId = carbonaraStep1.Id };
        var carbonaraStepIngredient2 = new StepRecipeIngredient { Id = -6, RecipeIngredientId = carbonaraEgg.Id, StepId = carbonaraStep2.Id };
        var carbonaraStepIngredient3 = new StepRecipeIngredient { Id = -7, RecipeIngredientId = carbonaraCheese.Id, StepId = carbonaraStep2.Id };
        var carbonaraStepIngredient4 = new StepRecipeIngredient { Id = -8, RecipeIngredientId = carbonaraBacon.Id, StepId = carbonaraStep3.Id };
        var carbonaraStepIngredient5 = new StepRecipeIngredient { Id = -9, RecipeIngredientId = carbonaraPepper.Id, StepId = carbonaraStep4.Id };


        // Create Tomato Sauce Recipe
        var tomatoSauce = new Recipe
        {
            Id = -3,
            Name = "Tomato Sauce",
            Description = "Classic tomato sauce for pizza and pasta."
        };

        // Images
        var tomatoSauceImage1 = new Image { Id = -6, FileName = "tomatosauce.jpg", Content = GetImageContent("tomatosauce.jpg"), UploadDate = DateTime.Now, RecipeId = tomatoSauce.Id };

        // Create Tomato Sauce ingredients
        var tomatoSauceTomatoes = new IngredientAsIngredient { Id = -10, Quantity = 2, UnitId = cup.Id, IngredientId = tomatoes.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceOliveOil = new IngredientAsIngredient { Id = -11, Quantity = 2, UnitId = tablespoon.Id, IngredientId = oliveOil.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceGarlic = new IngredientAsIngredient { Id = -12, Quantity = 3, UnitId = pcs.Id, IngredientId = garlic.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceSalt = new IngredientAsIngredient { Id = -13, Quantity = 1, UnitId = teaspoon.Id, IngredientId = salt.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceSugar = new IngredientAsIngredient { Id = -14, Quantity = 1, UnitId = teaspoon.Id, IngredientId = sugar.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceDriedBasil = new IngredientAsIngredient { Id = -15, Quantity = 1, UnitId = teaspoon.Id, IngredientId = driedBasil.Id, RecipeId = tomatoSauce.Id };
        var tomatoSauceDriedOregano = new IngredientAsIngredient { Id = -16, Quantity = 1, UnitId = teaspoon.Id, IngredientId = driedOregano.Id, RecipeId = tomatoSauce.Id };

        // Create Tomato Sauce instructions
        var tomatoSauceInstructions = new Instruction
        {
            Id = -3,
            RecipeId = tomatoSauce.Id
        };

        // Create individual steps for Tomato Sauce instructions
        var tomatoSauceStep1 = new Step { Id = -10, Text = "Heat olive oil in a saucepan over medium heat.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 1};
        var tomatoSauceStep2 = new Step { Id = -11, Text = "Add garlic and sauté until fragrant.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 2};
        var tomatoSauceStep3 = new Step { Id = -12, Text = "Add tomatoes, salt, sugar, dried basil, and dried oregano.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 3 };
        var tomatoSauceStep4 = new Step { Id = -13, Text = "Simmer for 30-45 minutes, stirring occasionally.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 4 };

        var tomatoSauceStepIngredient1 = new StepRecipeIngredient { Id = -10, RecipeIngredientId = tomatoSauceOliveOil.Id, StepId = tomatoSauceStep1.Id };
        var tomatoSauceStepIngredient2 = new StepRecipeIngredient { Id = -11, RecipeIngredientId = tomatoSauceGarlic.Id, StepId = tomatoSauceStep2.Id };
        var tomatoSauceStepIngredient3 = new StepRecipeIngredient { Id = -12, RecipeIngredientId = tomatoSauceTomatoes.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient4 = new StepRecipeIngredient { Id = -13, RecipeIngredientId = tomatoSauceSalt.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient5 = new StepRecipeIngredient { Id = -14, RecipeIngredientId = tomatoSauceSugar.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient6 = new StepRecipeIngredient { Id = -15, RecipeIngredientId = tomatoSauceDriedBasil.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient7 = new StepRecipeIngredient { Id = -16, RecipeIngredientId = tomatoSauceDriedOregano.Id, StepId = tomatoSauceStep3.Id };

        // Create Pizza dough recipe
        var pizzaDough = new Recipe
        {
            Id = -4,
            Name = "Pizza Dough",
            Description = "Homemade pizza dough.",
        };

        // Images
        var pizzaDoughImage1 = new Image { Id = -7, FileName = "pizzaadoucg.jpg", Content = GetImageContent("pizzaadoucg.jpg"), UploadDate = DateTime.Now, RecipeId = pizzaDough.Id };

        // Create Pizza Dough ingredients
        var pizzaDoughFlour = new IngredientAsIngredient { Id = -17, Quantity = 2, UnitId = cup.Id, IngredientId = flour.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughWater = new IngredientAsIngredient { Id = -18, Quantity = 1, UnitId = cup.Id, IngredientId = water.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughYeast = new IngredientAsIngredient { Id = -19, Quantity = 1, UnitId = tablespoon.Id, IngredientId = yeast.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughSugar = new IngredientAsIngredient { Id = -20, Quantity = 1, UnitId = teaspoon.Id, IngredientId = sugar.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughSalt = new IngredientAsIngredient { Id = -21, Quantity = 1, UnitId = teaspoon.Id, IngredientId = salt.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughOliveOil = new IngredientAsIngredient { Id = -22, Quantity = 2, UnitId = tablespoon.Id, IngredientId = oliveOil.Id, RecipeId = pizzaDough.Id };

        // Create Pizza Dough instructions
        var pizzaDoughInstructions = new Instruction
        {
            Id = -4,
            RecipeId = pizzaDough.Id
        };

        // Create individual steps for Pizza Dough instructions
        var pizzaDoughStep1 = new Step { Id = -14, Text = "In a bowl, combine warm water, yeast, and sugar. Let it sit for 5-10 minutes until frothy.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 1 };
        var pizzaDoughStep2 = new Step { Id = -15, Text = "In a large bowl, mix flour and salt. Make a well in the center and pour in the yeast mixture and olive oil.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 2 };
        var pizzaDoughStep3 = new Step { Id = -16, Text = "Mix until the dough comes together. Knead the dough on a floured surface until smooth.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 3 };
        var pizzaDoughStep4 = new Step { Id = -17, Text = "Place the dough in a lightly oiled bowl, cover with a damp cloth, and let it rise for about 1 hour or until doubled in size.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 4 };

        var pizzaDoughStepIngredient1 = new StepRecipeIngredient { Id = -17, RecipeIngredientId = pizzaDoughWater.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient2 = new StepRecipeIngredient { Id = -18, RecipeIngredientId = pizzaDoughYeast.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient3 = new StepRecipeIngredient { Id = -19, RecipeIngredientId = pizzaDoughSugar.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient4 = new StepRecipeIngredient { Id = -20, RecipeIngredientId = pizzaDoughFlour.Id, StepId = pizzaDoughStep2.Id };
        var pizzaDoughStepIngredient5 = new StepRecipeIngredient { Id = -21, RecipeIngredientId = pizzaDoughSalt.Id, StepId = pizzaDoughStep2.Id };
        var pizzaDoughStepIngredient6 = new StepRecipeIngredient { Id = -22, RecipeIngredientId = pizzaDoughOliveOil.Id, StepId = pizzaDoughStep2.Id };

        // Create Pizza recipe
        var pizza = new Recipe
        {
            Id = -5,
            Name = "Pizza",
            Description = "Homemade pizza with tomato sauce and cheese topping.",
        };

        // Images
        var pizzaImage1 = new Image { Id = -8, FileName = "pizza.jfif", Content = GetImageContent("pizza.jfif"), UploadDate = DateTime.Now, RecipeId = pizza.Id };

        // Create Pizza ingredients
        var pizzaCheese = new IngredientAsIngredient { Id = -23, Quantity = 2, UnitId = cup.Id, IngredientId = cheese.Id, RecipeId = pizza.Id };
        var pizzaTomatoSauce = new RecipeAsIngredient { Id = -24, Quantity = 1, UnitId = cup.Id, UsedRecipeId = tomatoSauce.Id, RecipeId = pizza.Id };
        var pizzaPizzaDough = new RecipeAsIngredient { Id = -25, Quantity = 1, UnitId = pcs.Id, UsedRecipeId = pizzaDough.Id, RecipeId = pizza.Id };

        // Create Pizza instructions
        var pizzaInstructions = new Instruction
        {
            Id = -5,
            RecipeId = pizza.Id
        };

        var pizzaStep1 = new Step { Id = -18, Text = "Preheat the oven to 450°F.", InstructionId = pizzaInstructions.Id, StepNumber = 1 };
        var pizzaStep2 = new Step { Id = -19, Text = "Roll out the pizza dough into a round shape.", InstructionId = pizzaInstructions.Id, StepNumber = 2 };
        var pizzaStep3 = new Step { Id = -20, Text = "Spread the tomato sauce evenly over the dough.", InstructionId = pizzaInstructions.Id, StepNumber = 3 };
        var pizzaStep4 = new Step { Id = -21, Text = "Sprinkle cheese over the sauce.", InstructionId = pizzaInstructions.Id, StepNumber = 4 };
        var pizzaStep5 = new Step { Id = -22, Text = "Bake in the preheated oven for 15-20 minutes or until crust is golden and cheese is melted.", InstructionId = pizzaInstructions.Id, StepNumber = 5 };

        var pizzaStepIngredient1 = new StepRecipeIngredient { Id = -23, RecipeIngredientId = pizzaPizzaDough.Id, StepId = pizzaStep2.Id };
        var pizzaStepIngredient2 = new StepRecipeIngredient { Id = -24, RecipeIngredientId = pizzaTomatoSauce.Id, StepId = pizzaStep3.Id };
        var pizzaStepIngredient3 = new StepRecipeIngredient { Id = -25, RecipeIngredientId = pizzaCheese.Id, StepId = pizzaStep4.Id };

        // Add to DbContext
        modelBuilder.Entity<Unit>().HasData(cup, tablespoon, teaspoon, slice, pinch, pcs);
        modelBuilder.Entity<Ingredient>().HasData(pasta, egg, cheese, bacon, butter, salt, pepper, tomatoes, oliveOil, garlic, driedBasil, driedOregano, flour, water, yeast, sugar);
        modelBuilder.Entity<Step>().HasData(
            scrambledEggsStep1, scrambledEggsStep2, scrambledEggsStep3, scrambledEggsStep4, scrambledEggsStep5,
            carbonaraStep1, carbonaraStep2, carbonaraStep3, carbonaraStep4,
            tomatoSauceStep1, tomatoSauceStep2, tomatoSauceStep3, tomatoSauceStep4,
            pizzaDoughStep1, pizzaDoughStep2, pizzaDoughStep3, pizzaDoughStep4,
            pizzaStep1, pizzaStep2, pizzaStep3, pizzaStep4, pizzaStep5
        );
        modelBuilder.Entity<Instruction>().HasData(scrambledEggsInstructions, carbonaraInstructions, pizzaDoughInstructions, tomatoSauceInstructions, pizzaInstructions);
        modelBuilder.Entity<IngredientAsIngredient>().HasData(
            scrambledButter, scrambledEgg, scrambledPepper, scrambledSalt,
            carbonaraBacon, carbonaraCheese, carbonaraEgg, carbonaraPasta, carbonaraPepper,
            tomatoSauceDriedBasil, tomatoSauceDriedOregano, tomatoSauceTomatoes, tomatoSauceGarlic, tomatoSauceOliveOil, tomatoSauceSalt, tomatoSauceSugar,
            pizzaDoughFlour, pizzaDoughOliveOil, pizzaDoughSalt, pizzaDoughSugar, pizzaDoughYeast, pizzaDoughWater,
            pizzaCheese
        );
        modelBuilder.Entity<RecipeAsIngredient>().HasData(
            pizzaTomatoSauce, pizzaPizzaDough
        );
        modelBuilder.Entity<Image>().HasData(
            carbonaraImage1, carbonaraImage2,
            scrambledEggsImage1, scrambledEggsImage2, scrambledEggsImage3,
            tomatoSauceImage1,
            pizzaDoughImage1,
            pizzaImage1
        );
        modelBuilder.Entity<Recipe>().HasData(scrambledEggs, pastaCarbonara, tomatoSauce, pizzaDough, pizza);

        modelBuilder.Entity<StepRecipeIngredient>().HasData(
            scrambledEggsStepIngredient1, scrambledEggsStepIngredient2, scrambledEggsStepIngredient3, scrambledEggsStepIngredient4,
            carbonaraStepIngredient1, carbonaraStepIngredient2, carbonaraStepIngredient3, carbonaraStepIngredient4, carbonaraStepIngredient5,
            tomatoSauceStepIngredient1, tomatoSauceStepIngredient2, tomatoSauceStepIngredient3, tomatoSauceStepIngredient4, tomatoSauceStepIngredient5, tomatoSauceStepIngredient6, tomatoSauceStepIngredient7,
            pizzaDoughStepIngredient1, pizzaDoughStepIngredient2, pizzaDoughStepIngredient3, pizzaDoughStepIngredient4, pizzaDoughStepIngredient5, pizzaDoughStepIngredient6,
            pizzaStepIngredient1, pizzaStepIngredient2, pizzaStepIngredient3
        );

        //modelBuilder.Entity<Step>()
        //        .HasMany(p => p.RecipeIngredients)
        //        .WithMany(t => t.Steps)
        //        .UsingEntity<Dictionary<string, object>>(
        //            "RecipeIngredientStep",
        //            r => r.HasOne<RecipeIngredient>().WithMany().HasForeignKey("RecipeIngredientId").OnDelete(DeleteBehavior.Cascade),
        //            l => l.HasOne<Step>().WithMany().HasForeignKey("StepId").OnDelete(DeleteBehavior.ClientCascade),
        //            je =>
        //            {
        //                je.HasKey("StepId", "RecipeIngredientId");
        //                je.HasData(
        //                    new { StepId = scrambledEggsStep1.Id, RecipeIngredientId = scrambledEggsStep1.Id },
        //                    new { StepId = scrambledEggsStep3.Id, RecipeIngredientId = scrambledButter.Id },
        //                    new { StepId = scrambledEggsStep5.Id, RecipeIngredientId = scrambledSalt.Id },
        //                    new { StepId = scrambledEggsStep5.Id, RecipeIngredientId = scrambledPepper.Id },

        //                    new { StepId = carbonaraStep1.Id, RecipeIngredientId = carbonaraPasta.Id },
        //                    new { StepId = carbonaraStep2.Id, RecipeIngredientId = carbonaraEgg.Id },
        //                    new { StepId = carbonaraStep2.Id, RecipeIngredientId = carbonaraCheese.Id },
        //                    new { StepId = carbonaraStep3.Id, RecipeIngredientId = carbonaraBacon.Id },
        //                    new { StepId = carbonaraStep4.Id, RecipeIngredientId = carbonaraPepper.Id },

        //                    new { StepId = tomatoSauceStep1.Id, RecipeIngredientId = tomatoSauceOliveOil.Id },
        //                    new { StepId = tomatoSauceStep2.Id, RecipeIngredientId = tomatoSauceGarlic.Id },
        //                    new { StepId = tomatoSauceStep3.Id, RecipeIngredientId = tomatoSauceTomatoes.Id },
        //                    new { StepId = tomatoSauceStep3.Id, RecipeIngredientId = tomatoSauceSalt.Id },
        //                    new { StepId = tomatoSauceStep3.Id, RecipeIngredientId = tomatoSauceSugar.Id },
        //                    new { StepId = tomatoSauceStep3.Id, RecipeIngredientId = tomatoSauceDriedBasil.Id },
        //                    new { StepId = tomatoSauceStep3.Id, RecipeIngredientId = tomatoSauceDriedOregano.Id },

        //                    new { StepId = pizzaDoughStep1.Id, RecipeIngredientId = pizzaDoughWater.Id },
        //                    new { StepId = pizzaDoughStep1.Id, RecipeIngredientId = pizzaDoughYeast.Id },
        //                    new { StepId = pizzaDoughStep1.Id, RecipeIngredientId = pizzaDoughSugar.Id },
        //                    new { StepId = pizzaDoughStep2.Id, RecipeIngredientId = pizzaDoughFlour.Id },
        //                    new { StepId = pizzaDoughStep2.Id, RecipeIngredientId = pizzaDoughSalt.Id },
        //                    new { StepId = pizzaDoughStep2.Id, RecipeIngredientId = pizzaDoughOliveOil.Id },

        //                    new { StepId = pizzaStep2.Id, RecipeIngredientId = pizzaPizzaDough.Id },
        //                    new { StepId = pizzaStep3.Id, RecipeIngredientId = pizzaTomatoSauce.Id },
        //                    new { StepId = pizzaStep4.Id, RecipeIngredientId = pizzaCheese.Id }
        //                );
        //            })
        //        .Navigation(t => t.RecipeIngredients).AutoInclude();
    }

    private static byte[] GetImageContent(string fileName)
    {
        // Read image file and convert to byte array
        var imagePath = Path.Combine(@"C:\Users\Max\source\repos\Recipe-Manager\Recipe-Manager\Images", fileName);
        return File.ReadAllBytes(imagePath);
    }
}
