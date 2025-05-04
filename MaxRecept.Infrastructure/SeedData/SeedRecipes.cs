using MaxRecept.Domain.Enums;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.SeedData;

public static class SeedRecipes
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Create users
        var user1 = new ApplicationUser
        {
            Id = "769adaa3-8848-48e2-8a6b-cbe6d977e644",
            UserName = "max.grindeback@outlook.com",
            NormalizedUserName = "MAX.GRINDEBACK@OUTLOOK.COM",
            Email = "max.grindeback@outlook.com",
            NormalizedEmail = "MAX.GRINDEBACK@OUTLOOK.COM",
            EmailConfirmed = false,
            PasswordHash = "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==",
            SecurityStamp = "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ",
            ConcurrencyStamp = "5c8279b9-b0db-4b2c-a21e-043aa59fa744",
            PhoneNumber = null,
            PhoneNumberConfirmed = false,
            TwoFactorEnabled = false,
            LockoutEnd = null,
            LockoutEnabled = true,
            AccessFailedCount = 0
        };
        var user2 = new ApplicationUser
        {
            Id = "769adaa3-8848-48e2-8a6b-cbe6d977e643",
            UserName = "maximus",
            NormalizedUserName = "MAXIMUS",
            Email = "max.grindeback1@outlook.com",
            NormalizedEmail = "MAX.GRINDEBACK1@OUTLOOK.COM",
            EmailConfirmed = false,
            PasswordHash = "AQAAAAIAAYagAAAAEIMP42wej8d0fruJhRw0NhgcO5U1CZXicz8HJMiZjPyxoKmO3Z5ttizwhSTjdBR1Cw==",
            SecurityStamp = "5TWNFKMB5EONZ7CEQ5MDGB3MF5T2VYOQ",
            ConcurrencyStamp = "5c8279b9-b0db-4b2c-a21e-043aa59fa744",
            PhoneNumber = null,
            PhoneNumberConfirmed = false,
            TwoFactorEnabled = false,
            LockoutEnd = null,
            LockoutEnabled = true,
            AccessFailedCount = 0
        };

        // Create Ingredient categories
        var dairy = new IngredientCategory { Id = 1, Name = "Mejeri" };
        var meat = new IngredientCategory { Id = 2, Name = "Kött" };
        var spices = new IngredientCategory { Id = 3, Name = "Kryddor" };
        var vegetables = new IngredientCategory { Id = 4, Name = "Grönsaker" };
        var other = new IngredientCategory { Id = 5, Name = "Övrigt" };

        // Existing Ingredients (translated + assigned categories)
        var pasta = new Ingredient { Id = 1, Name = "pasta", IngredientCategoryId = other.Id };
        var egg = new Ingredient { Id = 2, Name = "ägg", IngredientCategoryId = dairy.Id };
        var cheese = new Ingredient { Id = 3, Name = "ost", IngredientCategoryId = dairy.Id };
        var bacon = new Ingredient { Id = 4, Name = "bacon", IngredientCategoryId = meat.Id };
        var butter = new Ingredient { Id = 5, Name = "smör", IngredientCategoryId = dairy.Id };
        var salt = new Ingredient { Id = 6, Name = "salt", IngredientCategoryId = spices.Id };
        var pepper = new Ingredient { Id = 7, Name = "svartpeppar", IngredientCategoryId = spices.Id };
        var tomatoes = new Ingredient { Id = 8, Name = "tomater", IngredientCategoryId = vegetables.Id };
        var oliveOil = new Ingredient { Id = 9, Name = "olivolja", IngredientCategoryId = other.Id };
        var garlic = new Ingredient { Id = 10, Name = "vitlök", IngredientCategoryId = vegetables.Id };
        var driedBasil = new Ingredient { Id = 11, Name = "torkad basilika", IngredientCategoryId = spices.Id };
        var driedOregano = new Ingredient { Id = 12, Name = "torkad oregano", IngredientCategoryId = spices.Id };
        var flour = new Ingredient { Id = 13, Name = "mjöl", IngredientCategoryId = other.Id };
        var water = new Ingredient { Id = 14, Name = "vatten", IngredientCategoryId = other.Id };
        var yeast = new Ingredient { Id = 15, Name = "jäst", IngredientCategoryId = other.Id };
        var sugar = new Ingredient { Id = 16, Name = "socker", IngredientCategoryId = other.Id };
        var chicken = new Ingredient { Id = 17, Name = "kycklingfilé", IngredientCategoryId = meat.Id };
        var groundBeef = new Ingredient { Id = 18, Name = "nötfärs", IngredientCategoryId = meat.Id };
        var cream = new Ingredient { Id = 19, Name = "vispgrädde", IngredientCategoryId = dairy.Id };
        var parmesan = new Ingredient { Id = 20, Name = "parmesan", IngredientCategoryId = dairy.Id };
        var chiliFlakes = new Ingredient { Id = 21, Name = "chiliflakes", IngredientCategoryId = spices.Id };
        var paprikaPowder = new Ingredient { Id = 22, Name = "paprikapulver", IngredientCategoryId = spices.Id };
        var yellowOnion = new Ingredient { Id = 23, Name = "gul lök", IngredientCategoryId = vegetables.Id };
        var redBellPepper = new Ingredient { Id = 24, Name = "röd paprika", IngredientCategoryId = vegetables.Id };
        var soySauce = new Ingredient { Id = 25, Name = "sojasås", IngredientCategoryId = other.Id };
        var rice = new Ingredient { Id = 26, Name = "ris", IngredientCategoryId = other.Id };
        var lasagnaSheets = new Ingredient { Id = 27, Name = "lasagneplattor", IngredientCategoryId = other.Id };
        var milk = new Ingredient { Id = 28, Name = "mjölk", IngredientCategoryId = dairy.Id };
        var nutmeg = new Ingredient { Id = 29, Name = "muskotnöt", IngredientCategoryId = spices.Id };
        var bayLeaf = new Ingredient { Id = 30, Name = "lagerblad", IngredientCategoryId = spices.Id };
        var carrot = new Ingredient { Id = 31, Name = "morot", IngredientCategoryId = vegetables.Id };
        var celery = new Ingredient { Id = 32, Name = "selleri", IngredientCategoryId = vegetables.Id };
        var crushedTomatoes = new Ingredient { Id = 33, Name = "krossade tomater", IngredientCategoryId = vegetables.Id };

        // Create Units
        var cup = new Unit { Id = 1, Name = "kopp", ConversionFactor = 240.0 / 1000.0, Type = UnitType.Volume };
        var tablespoon = new Unit { Id = 2, Name = "msk", ConversionFactor = 15.0 / 1000.0, Type = UnitType.Volume };
        var teaspoon = new Unit { Id = 3, Name = "tsk", ConversionFactor = 5.0 / 1000.0, Type = UnitType.Volume };
        var slice = new Unit { Id = 4, Name = "skiva", Type = UnitType.Other };
        var pinch = new Unit { Id = 5, Name = "nypa", Type = UnitType.Other };
        var pcs = new Unit { Id = 6, Name = "st", Type = UnitType.Other };
        var kryddmatt = new Unit { Id = 7, Name = "krm", ConversionFactor = 1.0 / 1000.0, Type = UnitType.Volume };
        var deciliter = new Unit { Id = 8, Name = "dl", ConversionFactor = 100.0 / 1000.0, Type = UnitType.Volume };
        var liter = new Unit { Id = 9, Name = "l", ConversionFactor = 1.0, Type = UnitType.Volume };
        var gram = new Unit { Id = 10, Name = "g", ConversionFactor = 1.0, Type = UnitType.Weight };
        var kilogram = new Unit { Id = 11, Name = "kg", ConversionFactor = 1000.0, Type = UnitType.Weight };

        // Create Tags
        var tag1 = new RecipeTag { Id = 1, TagName = "Fredagsmys" };
        var tag2 = new RecipeTag { Id = 2, TagName = "Laktosfritt" };
        var tag3 = new RecipeTag { Id = 3, TagName = "Glutenfritt" };
        var tag4 = new RecipeTag { Id = 4, TagName = "Lunch" };
        var tag5 = new RecipeTag { Id = 5, TagName = "Julmat" };
        var tag6 = new RecipeTag { Id = 6, TagName = "Frukost" };
        var tag7 = new RecipeTag { Id = 7, TagName = "Vegetariskt" };
        var tag8 = new RecipeTag { Id = 8, TagName = "Veganskt" };
        var tag9 = new RecipeTag { Id = 9, TagName = "Snabbt & enkelt" };
        var tag10 = new RecipeTag { Id = 10, TagName = "Billigt" };
        var tag11 = new RecipeTag { Id = 11, TagName = "Lyxigt" };
        var tag12 = new RecipeTag { Id = 12, TagName = "Italienskt" };
        var tag13 = new RecipeTag { Id = 13, TagName = "Stark mat" };
        var tag14 = new RecipeTag { Id = 14, TagName = "Barnvänligt" };
        var tag15 = new RecipeTag { Id = 15, TagName = "Middag" };
        var tag16 = new RecipeTag { Id = 16, TagName = "Grillat" };
        var tag17 = new RecipeTag { Id = 17, TagName = "Picknick" };
        var tag18 = new RecipeTag { Id = 18, TagName = "Sockerfritt" };
        var tag19 = new RecipeTag { Id = 19, TagName = "Pasta" };

        // Create Scrambled Eggs recipe
        var scrambledEggs = new Recipe
        {
            Id = 1,
            Name = "Scrambled Eggs",
            Description = "Quick and easy scrambled eggs for breakfast.",
            Servings = 2,
            CreatedByUserId = user2.Id,
            CreatedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ModifiedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ActiveMinutes = 20,
            TotalMinutes = 20
        };

        // Tags
        var scrambledTag1 = new RecipeRecipeTag { Id = 1, RecipeTagId = tag4.Id, RecipeId = scrambledEggs.Id };
        var scrambledTag2 = new RecipeRecipeTag { Id = 2, RecipeTagId = tag6.Id, RecipeId = scrambledEggs.Id };
        var scrambledTag3 = new RecipeRecipeTag { Id = 3, RecipeTagId = tag3.Id, RecipeId = scrambledEggs.Id };

        // Images
        var scrambledEggsImage1 = new Image { Id = 1, Url = "https://maxreceptstorage.blob.core.windows.net/images/61464733-f337-4a51-8e1e-231e95339db5.jpg", FileName = "scrambledeggsyummy.jpg", RecipeId = scrambledEggs.Id, SortOrder = 0 };
        var scrambledEggsImage2 = new Image { Id = 2, Url = "https://maxreceptstorage.blob.core.windows.net/images/2ba97df5-67b2-48c4-88f7-468123c77976.jpg", FileName = "scrambledeggs.jpg", RecipeId = scrambledEggs.Id, SortOrder = 1 };
        var scrambledEggsImage3 = new Image { Id = 3, Url = "https://maxreceptstorage.blob.core.windows.net/images/ecffdeba-046e-4c07-a691-708d43dbc994.jpeg", FileName = "egssbread.jpeg", RecipeId = scrambledEggs.Id, SortOrder = 2 };

        // Create Scrambled Eggs ingredients
        var scrambledIngredientSet = new RecipeIngredientSet { Id = 1, RecipeId = scrambledEggs.Id };
        var scrambledEgg = new IngredientAsIngredient { Id = 1, Quantity = 4, UnitId = pcs.Id, IngredientId = egg.Id, RecipeIngredientSetId = scrambledIngredientSet.Id, SortOrder = 0 };
        var scrambledButter = new IngredientAsIngredient { Id = 2, Quantity = 1, UnitId = tablespoon.Id, IngredientId = butter.Id, RecipeIngredientSetId = scrambledIngredientSet.Id, SortOrder = 1 };
        var scrambledSalt = new IngredientAsIngredient { Id = 3, Quantity = 1, UnitId = pinch.Id, IngredientId = salt.Id, RecipeIngredientSetId = scrambledIngredientSet.Id, SortOrder = 2 };
        var scrambledPepper = new IngredientAsIngredient { Id = 4, Quantity = 1, UnitId = pinch.Id, IngredientId = pepper.Id, RecipeIngredientSetId = scrambledIngredientSet.Id, SortOrder = 3 };

        // Create Scrambled Eggs instructions
        var scrambledEggsInstructions = new Instruction
        {
            Id = 1,
            RecipeId = scrambledEggs.Id
        };

        // Create individual steps for Scrambled Eggs instructions
        var scrambledEggsStep1 = new Step { Id = 1, Text = "Crack the eggs into a bowl.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 1 };
        var scrambledEggsStep2 = new Step { Id = 2, Text = "Whisk the eggs until well combined.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 2 };
        var scrambledEggsStep3 = new Step { Id = 3, Text = "Heat a pan over medium heat and melt butter.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 3 };
        var scrambledEggsStep4 = new Step { Id = 4, Text = "Pour the eggs into the pan and cook, stirring gently.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 4 };
        var scrambledEggsStep5 = new Step { Id = 5, Text = "Season with salt and pepper to taste.", InstructionId = scrambledEggsInstructions.Id, StepNumber = 5 };

        var scrambledEggsStepIngredient1 = new StepRecipeIngredient { Id = 1, RecipeIngredientId = scrambledEgg.Id, StepId = scrambledEggsStep1.Id };
        var scrambledEggsStepIngredient2 = new StepRecipeIngredient { Id = 2, RecipeIngredientId = scrambledButter.Id, StepId = scrambledEggsStep3.Id };
        var scrambledEggsStepIngredient3 = new StepRecipeIngredient { Id = 3, RecipeIngredientId = scrambledSalt.Id, StepId = scrambledEggsStep5.Id };
        var scrambledEggsStepIngredient4 = new StepRecipeIngredient { Id = 4, RecipeIngredientId = scrambledPepper.Id, StepId = scrambledEggsStep5.Id };

        var scrambledEggsComment1 = new Comment
        {
            Id = 1,
            DisplayName = "Carl Åkersson",
            UserId = null,
            CreatedAtUtc = new DateTime(2025, 3, 26, 15, 12, 44, DateTimeKind.Utc),
            IpAddress = "185.212.45.98",
            IsDeleted = false,
            ParentId = null,
            RecipeId = scrambledEggs.Id,
            Text = "Ja vad ska man säga, det är ägg"
        };
        var scrambledEggsComment2 = new Comment
        {
            Id = 2,
            DisplayName = user2.UserName,
            UserId = user2.Id,
            CreatedAtUtc = new DateTime(2025, 3, 26, 15, 13, 44, DateTimeKind.Utc),
            IpAddress = "185.212.66.55",
            IsDeleted = false,
            ParentId = 1,
            RecipeId = scrambledEggs.Id,
            Text = "Värt att kommentera bara för att säga det?"
        };
        var scrambledEggsComment3 = new Comment
        {
            Id = 3,
            DisplayName = user1.UserName,
            UserId = user1.Id,
            CreatedAtUtc = new DateTime(2025, 3, 26, 15, 13, 44, DateTimeKind.Utc),
            IpAddress = "444.555.22.33",
            IsDeleted = false,
            ParentId = null,
            RecipeId = scrambledEggs.Id,
            Text = "Det var bra och enkelt att laga men det var alldeles för lite salt. Jag älskar salt. Allså på riktigt ääälskar! Så om du är som jag och älskar salt så skulle jag rekommendera att du har mer salt än vad som står i receptet. Speciellt ifall du ska äta í vardagsrummet och inte har salt där inne så kan det vara bra att salta tillräckligt i förväg."
        };
        var scrambledEggsComment4 = new Comment
        {
            Id = 4,
            DisplayName = user2.UserName,
            UserId = user2.Id,
            CreatedAtUtc = new DateTime(2025, 3, 27, 11, 15, 01, DateTimeKind.Utc),
            IpAddress = "185.212.66.55",
            IsDeleted = false,
            ParentId = 3,
            RecipeId = scrambledEggs.Id,
            Text = "Vänta borde jag ha mer eller mindre salt än vad som står?"
        };
        var scrambledEggsComment5 = new Comment
        {
            Id = 5,
            DisplayName = user1.UserName,
            UserId = user1.Id,
            CreatedAtUtc = new DateTime(2025, 3, 27, 19, 55, 12, DateTimeKind.Utc),
            IpAddress = "444.555.22.33",
            IsDeleted = false,
            ParentId = 4,
            RecipeId = scrambledEggs.Id,
            Text = "Mer salt. Kan du inte läsa eller?"
        };
        var scrambledEggsComment6 = new Comment
        {
            Id = 6,
            DisplayName = user1.UserName,
            UserId = user1.Id,
            CreatedAtUtc = new DateTime(2025, 3, 27, 19, 55, 12, DateTimeKind.Utc),
            IpAddress = "444.555.22.33",
            IsDeleted = true,
            ParentId = null,
            RecipeId = scrambledEggs.Id,
            Text = "Denna kommentar är borttagen"
        };
        var scrambledEggsComment7 = new Comment
        {
            Id = 7,
            DisplayName = user1.UserName,
            UserId = user1.Id,
            CreatedAtUtc = new DateTime(2025, 3, 27, 19, 55, 12, DateTimeKind.Utc),
            IpAddress = "444.555.22.33",
            IsDeleted = true,
            ParentId = null,
            RecipeId = scrambledEggs.Id,
            Text = "Här skriver jag något dumt så kommentaren kommer bli borttagen"
        };
        var scrambledEggsComment8 = new Comment
        {
            Id = 8,
            DisplayName = null,
            UserId = user1.Id,
            CreatedAtUtc = new DateTime(2025, 3, 28, 19, 55, 12, DateTimeKind.Utc),
            IpAddress = "444.555.22.39",
            IsDeleted = false,
            ParentId = 7,
            RecipeId = scrambledEggs.Id,
            Text = "Oj det var väl lite onödigt att säga så"
        };

        // Create Pasta Carbonara Recipe
        var pastaCarbonara = new Recipe
        {
            Id = 2,
            Name = "Pasta Carbonara",
            Description = "A classic Italian pasta dish with creamy sauce.",
            Servings = 1,
			CreatedByUserId = user1.Id,
            CreatedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ModifiedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ActiveMinutes = 15,
            TotalMinutes = 15
        };

        // Images
        var carbonaraImage1 = new Image { Id = 4, Url = "https://maxreceptstorage.blob.core.windows.net/images/cd8b2f3e-3b8d-4d60-88b5-3ab923df9d7d.png", FileName = "carb.png",  RecipeId = pastaCarbonara.Id, SortOrder = 0 };
        var carbonaraImage2 = new Image { Id = 5, Url = "https://maxreceptstorage.blob.core.windows.net/images/c9c7e878-9136-484c-816b-d19ad3e218fa.jfif", FileName = "carbonara.jfif", RecipeId = pastaCarbonara.Id, SortOrder = 1 };

        // Create Pasta Carbonara ingredients
        var carbonaraIngredientSet = new RecipeIngredientSet { Id = 2, RecipeId = pastaCarbonara.Id };
        var carbonaraPasta = new IngredientAsIngredient { Id = 5, Quantity = 2, UnitId = cup.Id, IngredientId = pasta.Id, RecipeIngredientSetId = carbonaraIngredientSet.Id, SortOrder = 0 };
        var carbonaraCheese = new IngredientAsIngredient { Id = 6, Quantity = 3, UnitId = tablespoon.Id, IngredientId = cheese.Id, RecipeIngredientSetId = carbonaraIngredientSet.Id, SortOrder = 1 };
        var carbonaraBacon = new IngredientAsIngredient { Id = 7, Quantity = 4, UnitId = slice.Id, IngredientId = bacon.Id, RecipeIngredientSetId = carbonaraIngredientSet.Id, SortOrder = 2 };
        var carbonaraPepper = new IngredientAsIngredient { Id = 8, Quantity = 1, UnitId = pinch.Id, IngredientId = pepper.Id, RecipeIngredientSetId = carbonaraIngredientSet.Id, SortOrder = 3 };
        var carbonaraEgg = new IngredientAsIngredient { Id = 9, Quantity = 1, UnitId = pcs.Id, IngredientId = egg.Id, RecipeIngredientSetId = carbonaraIngredientSet.Id, SortOrder = 4 };

        // Create Pasta Carbonara instructions
        var carbonaraInstructions = new Instruction
        {
            Id = 2,
            RecipeId = pastaCarbonara.Id
        };

        // Create individual steps for Pasta Carbonara instructions
        var carbonaraStep1 = new Step { Id = 6, Text = "Cook the pasta according to package instructions.", InstructionId = carbonaraInstructions.Id, StepNumber = 1 };
        var carbonaraStep2 = new Step { Id = 7, Text = "In a bowl, whisk eggs and grated cheese together.", InstructionId = carbonaraInstructions.Id, StepNumber = 2 };
        var carbonaraStep3 = new Step { Id = 8, Text = "Cook bacon in a pan until crispy.", InstructionId = carbonaraInstructions.Id, StepNumber = 3 };
        var carbonaraStep4 = new Step { Id = 9, Text = "Mix cooked pasta with the egg mixture, adding bacon and black pepper.", InstructionId = carbonaraInstructions.Id, StepNumber = 4 };

        var carbonaraStepIngredient1 = new StepRecipeIngredient { Id = 5, RecipeIngredientId = carbonaraPasta.Id, StepId = carbonaraStep1.Id };
        var carbonaraStepIngredient2 = new StepRecipeIngredient { Id = 6, RecipeIngredientId = carbonaraEgg.Id, StepId = carbonaraStep2.Id };
        var carbonaraStepIngredient3 = new StepRecipeIngredient { Id = 7, RecipeIngredientId = carbonaraCheese.Id, StepId = carbonaraStep2.Id };
        var carbonaraStepIngredient4 = new StepRecipeIngredient { Id = 8, RecipeIngredientId = carbonaraBacon.Id, StepId = carbonaraStep3.Id };
        var carbonaraStepIngredient5 = new StepRecipeIngredient { Id = 9, RecipeIngredientId = carbonaraPepper.Id, StepId = carbonaraStep4.Id };


        // Create Tomato Sauce Recipe
        var tomatoSauce = new Recipe
        {
            Id = 3,
            Name = "Tomato Sauce",
            Description = "Classic tomato sauce for pizza and pasta.",
            Servings = 2,
			CreatedByUserId = user2.Id,
            CreatedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ModifiedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ActiveMinutes = 120,
            TotalMinutes = 120
        };

        // Images
        var tomatoSauceImage1 = new Image { Id = 6, Url = "https://maxreceptstorage.blob.core.windows.net/images/46738a0d-3c4b-429f-9559-2d1f5acbee6a.jpg", FileName = "tomatosauce.jpg", RecipeId = tomatoSauce.Id, SortOrder = 0 };

        // Create Tomato Sauce ingredients
        var tomatoSauceIngredientSet = new RecipeIngredientSet { Id = 3, RecipeId = tomatoSauce.Id };
        var tomatoSauceTomatoes = new IngredientAsIngredient { Id = 10, Quantity = 2, UnitId = cup.Id, IngredientId = tomatoes.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 0 };
        var tomatoSauceOliveOil = new IngredientAsIngredient { Id = 11, Quantity = 2, UnitId = tablespoon.Id, IngredientId = oliveOil.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 1 };
        var tomatoSauceGarlic = new IngredientAsIngredient { Id = 12, Quantity = 3, UnitId = pcs.Id, IngredientId = garlic.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 2};
        var tomatoSauceSalt = new IngredientAsIngredient { Id = 13, Quantity = 1, UnitId = teaspoon.Id, IngredientId = salt.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 3 };
        var tomatoSauceSugar = new IngredientAsIngredient { Id = 14, Quantity = 1, UnitId = teaspoon.Id, IngredientId = sugar.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 4 };
        var tomatoSauceDriedBasil = new IngredientAsIngredient { Id = 15, Quantity = 1, UnitId = teaspoon.Id, IngredientId = driedBasil.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 5 };
        var tomatoSauceDriedOregano = new IngredientAsIngredient { Id = 16, Quantity = 1, UnitId = teaspoon.Id, IngredientId = driedOregano.Id, RecipeIngredientSetId = tomatoSauceIngredientSet.Id, SortOrder = 6 };

        // Create Tomato Sauce instructions
        var tomatoSauceInstructions = new Instruction
        {
            Id = 3,
            RecipeId = tomatoSauce.Id
        };

        // Create individual steps for Tomato Sauce instructions
        var tomatoSauceStep1 = new Step { Id = 10, Text = "Heat olive oil in a saucepan over medium heat.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 1};
        var tomatoSauceStep2 = new Step { Id = 11, Text = "Add garlic and sauté until fragrant.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 2};
        var tomatoSauceStep3 = new Step { Id = 12, Text = "Add tomatoes, salt, sugar, dried basil, and dried oregano.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 3 };
        var tomatoSauceStep4 = new Step { Id = 13, Text = "Simmer for 3045 minutes, stirring occasionally.", InstructionId = tomatoSauceInstructions.Id, StepNumber = 4 };

        var tomatoSauceStepIngredient1 = new StepRecipeIngredient { Id = 10, RecipeIngredientId = tomatoSauceOliveOil.Id, StepId = tomatoSauceStep1.Id };
        var tomatoSauceStepIngredient2 = new StepRecipeIngredient { Id = 11, RecipeIngredientId = tomatoSauceGarlic.Id, StepId = tomatoSauceStep2.Id };
        var tomatoSauceStepIngredient3 = new StepRecipeIngredient { Id = 12, RecipeIngredientId = tomatoSauceTomatoes.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient4 = new StepRecipeIngredient { Id = 13, RecipeIngredientId = tomatoSauceSalt.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient5 = new StepRecipeIngredient { Id = 14, RecipeIngredientId = tomatoSauceSugar.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient6 = new StepRecipeIngredient { Id = 15, RecipeIngredientId = tomatoSauceDriedBasil.Id, StepId = tomatoSauceStep3.Id };
        var tomatoSauceStepIngredient7 = new StepRecipeIngredient { Id = 16, RecipeIngredientId = tomatoSauceDriedOregano.Id, StepId = tomatoSauceStep3.Id };

        // Create Pizza dough recipe
        var pizzaDough = new Recipe
        {
            Id = 4,
            Name = "Pizza Dough",
            Description = "Homemade pizza dough.",
            Servings = 2,
			CreatedByUserId = user2.Id,
            CreatedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ModifiedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ActiveMinutes = 30,
            TotalMinutes = 120
        };

        // Tags
        var pizzaDoughTag1 = new RecipeRecipeTag { Id = 4, RecipeTagId = tag1.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughTag2 = new RecipeRecipeTag { Id = 5, RecipeTagId = tag2.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughTag3 = new RecipeRecipeTag { Id = 6, RecipeTagId = tag3.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughTag4 = new RecipeRecipeTag { Id = 7, RecipeTagId = tag4.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughTag5 = new RecipeRecipeTag { Id = 8, RecipeTagId = tag5.Id, RecipeId = pizzaDough.Id };
        var pizzaDoughTag6 = new RecipeRecipeTag { Id = 9, RecipeTagId = tag6.Id, RecipeId = pizzaDough.Id };

        // Images
        var pizzaDoughImage1 = new Image { Id = 7, Url = "https://maxreceptstorage.blob.core.windows.net/images/5c71724e-5391-4896-bb7e-43cb60618f49.jpg", FileName = "pizzaadoucg.jpg", RecipeId = pizzaDough.Id, SortOrder = 0 };

        // Create Pizza Dough ingredients
        var pizzaDoughIngredientSet = new RecipeIngredientSet { Id = 4, RecipeId = pizzaDough.Id };
        var pizzaDoughFlour = new IngredientAsIngredient { Id = 17, Quantity = 2, UnitId = cup.Id, IngredientId = flour.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 0 };
        var pizzaDoughWater = new IngredientAsIngredient { Id = 18, Quantity = 1, UnitId = cup.Id, IngredientId = water.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 1 };
        var pizzaDoughYeast = new IngredientAsIngredient { Id = 19, Quantity = 1, UnitId = tablespoon.Id, IngredientId = yeast.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 2 };
        var pizzaDoughSugar = new IngredientAsIngredient { Id = 20, Quantity = 1, UnitId = teaspoon.Id, IngredientId = sugar.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 3 };
        var pizzaDoughSalt = new IngredientAsIngredient { Id = 21, Quantity = 1, UnitId = teaspoon.Id, IngredientId = salt.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 4 };
        var pizzaDoughOliveOil = new IngredientAsIngredient { Id = 22, Quantity = 2, UnitId = tablespoon.Id, IngredientId = oliveOil.Id, RecipeIngredientSetId = pizzaDoughIngredientSet.Id, SortOrder = 5 };

        // Create Pizza Dough instructions
        var pizzaDoughInstructions = new Instruction
        {
            Id = 4,
            RecipeId = pizzaDough.Id
        };

        // Create individual steps for Pizza Dough instructions
        var pizzaDoughStep1 = new Step { Id = 14, Text = "In a bowl, combine warm water, yeast, and sugar. Let it sit for 510 minutes until frothy.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 1 };
        var pizzaDoughStep2 = new Step { Id = 15, Text = "In a large bowl, mix flour and salt. Make a well in the center and pour in the yeast mixture and olive oil.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 2 };
        var pizzaDoughStep3 = new Step { Id = 16, Text = "Mix until the dough comes together. Knead the dough on a floured surface until smooth.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 3 };
        var pizzaDoughStep4 = new Step { Id = 17, Text = "Place the dough in a lightly oiled bowl, cover with a damp cloth, and let it rise for about 1 hour or until doubled in size.", InstructionId = pizzaDoughInstructions.Id, StepNumber = 4 };

        var pizzaDoughStepIngredient1 = new StepRecipeIngredient { Id = 17, RecipeIngredientId = pizzaDoughWater.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient2 = new StepRecipeIngredient { Id = 18, RecipeIngredientId = pizzaDoughYeast.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient3 = new StepRecipeIngredient { Id = 19, RecipeIngredientId = pizzaDoughSugar.Id, StepId = pizzaDoughStep1.Id };
        var pizzaDoughStepIngredient4 = new StepRecipeIngredient { Id = 20, RecipeIngredientId = pizzaDoughFlour.Id, StepId = pizzaDoughStep2.Id };
        var pizzaDoughStepIngredient5 = new StepRecipeIngredient { Id = 21, RecipeIngredientId = pizzaDoughSalt.Id, StepId = pizzaDoughStep2.Id };
        var pizzaDoughStepIngredient6 = new StepRecipeIngredient { Id = 22, RecipeIngredientId = pizzaDoughOliveOil.Id, StepId = pizzaDoughStep2.Id };

        // Create Pizza recipe
        var pizza = new Recipe
        {
            Id = 5,
            Name = "Pizza",
            Description = "Homemade pizza with tomato sauce and cheese topping.",
            Servings = 2,
			CreatedByUserId = user2.Id,
            CreatedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ModifiedDateUtc = new DateTime(2025, 3, 8, 15, 22, 38, 247, DateTimeKind.Local).AddTicks(6864),
            ActiveMinutes = 40,
            TotalMinutes = 40
        };

        // Images
        var pizzaImage1 = new Image { Id = 8, Url = "https://maxreceptstorage.blob.core.windows.net/images/c66a66b2-1370-49f4-b57b-17b893e94a81.jfif", FileName = "pizza.jfif", RecipeId = pizza.Id, SortOrder = 0 };

        // Create Pizza ingredients
        var pizzaIngredientSet = new RecipeIngredientSet { Id = 5, RecipeId = pizza.Id };
        var pizzaCheese = new IngredientAsIngredient { Id = 23, Quantity = 2, UnitId = cup.Id, IngredientId = cheese.Id, RecipeIngredientSetId = pizzaIngredientSet.Id, SortOrder = 0 };
        var pizzaTomatoSauce = new RecipeAsIngredient { Id = 24, Quantity = 1, UnitId = cup.Id, UsedRecipeId = tomatoSauce.Id, RecipeIngredientSetId = pizzaIngredientSet.Id, SortOrder = 1 };
        var pizzaPizzaDough = new RecipeAsIngredient { Id = 25, Quantity = 1, UnitId = pcs.Id, UsedRecipeId = pizzaDough.Id, RecipeIngredientSetId = pizzaIngredientSet.Id, SortOrder = 2 };

        // Create Pizza instructions
        var pizzaInstructions = new Instruction
        {
            Id = 5,
            RecipeId = pizza.Id
        };

        var pizzaStep1 = new Step { Id = 18, Text = "Preheat the oven to 450°F.", InstructionId = pizzaInstructions.Id, StepNumber = 1 };
        var pizzaStep2 = new Step { Id = 19, Text = "Roll out the pizza dough into a round shape.", InstructionId = pizzaInstructions.Id, StepNumber = 2 };
        var pizzaStep3 = new Step { Id = 20, Text = "Spread the tomato sauce evenly over the dough.", InstructionId = pizzaInstructions.Id, StepNumber = 3 };
        var pizzaStep4 = new Step { Id = 21, Text = "Sprinkle cheese over the sauce.", InstructionId = pizzaInstructions.Id, StepNumber = 4 };
        var pizzaStep5 = new Step { Id = 22, Text = "Bake in the preheated oven for 1520 minutes or until crust is golden and cheese is melted.", InstructionId = pizzaInstructions.Id, StepNumber = 5 };

        var pizzaStepIngredient1 = new StepRecipeIngredient { Id = 23, RecipeIngredientId = pizzaPizzaDough.Id, StepId = pizzaStep2.Id };
        var pizzaStepIngredient2 = new StepRecipeIngredient { Id = 24, RecipeIngredientId = pizzaTomatoSauce.Id, StepId = pizzaStep3.Id };
        var pizzaStepIngredient3 = new StepRecipeIngredient { Id = 25, RecipeIngredientId = pizzaCheese.Id, StepId = pizzaStep4.Id };

        // Create Bruschetta Recipe
        var bruschettaAndGarlicBread = new Recipe
        {
            Id = 6,
            Name = "Bruschetta & Garlic Bread",
            Description = "Two quick and delicious appetizers perfect for any occasion.",
            Servings = 2,
            CreatedByUserId = user1.Id,
            CreatedDateUtc = new DateTime(2025, 3, 24, 15, 0, 0, DateTimeKind.Local),
            ModifiedDateUtc = new DateTime(2025, 3, 24, 15, 0, 0, DateTimeKind.Local),
            ActiveMinutes = 60,
            TotalMinutes = 60
        };

        // Create Bruschetta ingredients
        var bruschettaIngredientSet1 = new RecipeIngredientSet { Id = 6, RecipeId = bruschettaAndGarlicBread.Id, Title = "Bruschetta" };
        var bruschettaIngredientSet2 = new RecipeIngredientSet { Id = 7, RecipeId = bruschettaAndGarlicBread.Id, Title = "Garlic bread"};

        var bruschettaBread = new IngredientAsIngredient { Id = 26, Quantity = 4, UnitId = slice.Id, IngredientId = flour.Id, RecipeIngredientSetId = bruschettaIngredientSet1.Id, SortOrder = 0 };
        var bruschettaTomatoes = new IngredientAsIngredient { Id = 27, Quantity = 2, UnitId = cup.Id, IngredientId = tomatoes.Id, RecipeIngredientSetId = bruschettaIngredientSet1.Id, SortOrder = 1 };
        var bruschettaGarlic = new IngredientAsIngredient { Id = 28, Quantity = 1, UnitId = pcs.Id, IngredientId = garlic.Id, RecipeIngredientSetId = bruschettaIngredientSet1.Id, SortOrder = 2 };
        var bruschettaOliveOil = new IngredientAsIngredient { Id = 29, Quantity = 2, UnitId = tablespoon.Id, IngredientId = oliveOil.Id, RecipeIngredientSetId = bruschettaIngredientSet1.Id, SortOrder = 3 };
        var bruschettaBasil = new IngredientAsIngredient { Id = 30, Quantity = 1, UnitId = teaspoon.Id, IngredientId = driedBasil.Id, RecipeIngredientSetId = bruschettaIngredientSet1.Id, SortOrder = 4 };

        var garlicBreadBread = new IngredientAsIngredient { Id = 31, Quantity = 4, UnitId = slice.Id, IngredientId = flour.Id, RecipeIngredientSetId = bruschettaIngredientSet2.Id, SortOrder = 0 };
        var garlicBreadGarlic = new IngredientAsIngredient { Id = 32, Quantity = 2, UnitId = pcs.Id, IngredientId = garlic.Id, RecipeIngredientSetId = bruschettaIngredientSet2.Id, SortOrder = 1 };
        var garlicBreadButter = new IngredientAsIngredient { Id = 33, Quantity = 2, UnitId = tablespoon.Id, IngredientId = butter.Id, RecipeIngredientSetId = bruschettaIngredientSet2.Id, SortOrder = 2};
        var garlicBreadCheese = new IngredientAsIngredient { Id = 34, Quantity = 1, UnitId = cup.Id, IngredientId = cheese.Id, RecipeIngredientSetId = bruschettaIngredientSet2.Id, SortOrder = 3 };

        // Create Bruschetta instructions
        var bruschettaInstruction = new Instruction
        {
            Id = 6,
            RecipeId = bruschettaAndGarlicBread.Id,
            Title = "Bruschetta"
        };

        var garlicBreadInstruction = new Instruction
        {
            Id = 7,
            RecipeId = bruschettaAndGarlicBread.Id,
            Title = "Garlic Bread"
        };

        // Bruschetta steps
        var bruschettaStep1 = new Step { Id = 23, InstructionId = bruschettaInstruction.Id, StepNumber = 1, Text = "Chop the tomatoes and garlic finely." };
        var bruschettaStep2 = new Step { Id = 24, InstructionId = bruschettaInstruction.Id, StepNumber = 2, Text = "Mix tomatoes, garlic, basil, and olive oil in a bowl." };
        var bruschettaStep3 = new Step { Id = 25, InstructionId = bruschettaInstruction.Id, StepNumber = 3, Text = "Toast the bread slices until golden brown." };
        var bruschettaStep4 = new Step { Id = 26, InstructionId = bruschettaInstruction.Id, StepNumber = 4, Text = "Spoon the tomato mixture onto the toasted bread and serve." };

        // Garlic Bread steps
        var garlicBreadStep1 = new Step { Id = 27, InstructionId = garlicBreadInstruction.Id, StepNumber = 1, Text = "Mix softened butter with minced garlic." };
        var garlicBreadStep2 = new Step { Id = 28, InstructionId = garlicBreadInstruction.Id, StepNumber = 2, Text = "Spread garlic butter on each slice of bread." };
        var garlicBreadStep3 = new Step { Id = 29, InstructionId = garlicBreadInstruction.Id, StepNumber = 3, Text = "Sprinkle grated cheese on top of the bread slices."};
        var garlicBreadStep4 = new Step { Id = 30, InstructionId = garlicBreadInstruction.Id, StepNumber = 4, Text = "Bake in the oven at 180°C for 10 minutes or until golden and crispy." };

        // Bruschetta step ingredients
        var bruschettaStepIngredient1 = new StepRecipeIngredient { Id = 26, RecipeIngredientId = bruschettaTomatoes.Id, StepId = bruschettaStep1.Id };
        var bruschettaStepIngredient2 = new StepRecipeIngredient { Id = 27, RecipeIngredientId = bruschettaGarlic.Id, StepId = bruschettaStep1.Id };
        var bruschettaStepIngredient3 = new StepRecipeIngredient { Id = 28, RecipeIngredientId = bruschettaBasil.Id, StepId = bruschettaStep2.Id };
        var bruschettaStepIngredient4 = new StepRecipeIngredient { Id = 29, RecipeIngredientId = bruschettaOliveOil.Id, StepId = bruschettaStep2.Id };
        var bruschettaStepIngredient5 = new StepRecipeIngredient { Id = 30, RecipeIngredientId = bruschettaBread.Id, StepId = bruschettaStep3.Id };

        // Garlic Bread step ingredients
        var garlicBreadStepIngredient1 = new StepRecipeIngredient { Id = 31, RecipeIngredientId = garlicBreadGarlic.Id, StepId = garlicBreadStep1.Id };
        var garlicBreadStepIngredient2 = new StepRecipeIngredient { Id = 32, RecipeIngredientId = garlicBreadButter.Id, StepId = garlicBreadStep1.Id };
        var garlicBreadStepIngredient3 = new StepRecipeIngredient { Id = 33, RecipeIngredientId = garlicBreadBread.Id, StepId = garlicBreadStep2.Id };
        var garlicBreadStepIngredient4 = new StepRecipeIngredient { Id = 34, RecipeIngredientId = garlicBreadCheese.Id, StepId = garlicBreadStep3.Id };

        var bruschettaComment1 = new Comment
        {
            Id = 9,
            DisplayName = "Carl Åkersson",
            UserId = null,
            CreatedAtUtc = new DateTime(2025, 3, 26, 15, 12, 44, DateTimeKind.Utc),
            IpAddress = "185.212.45.98",
            IsDeleted = false,
            ParentId = null,
            RecipeId = bruschettaAndGarlicBread.Id,
            Text = "Woooow det var såå gott"
        };

        // Create Lasagna recipe
        var lasagna = new Recipe
        {
            Id = 7,
            Name = "Klassisk Lasagne",
            Description = "En klassisk italiensk lasagne med köttfärssås, béchamelsås och gratinerad ost. Perfekt till helgmiddag. Går utmärkt att både värma i micron och att lägga i frysen.",
            Servings = 4,
            CreatedByUserId = user2.Id,
            CreatedDateUtc = new DateTime(2025, 4, 21, 12, 0, 0, DateTimeKind.Utc),
            ModifiedDateUtc = new DateTime(2025, 4, 21, 12, 0, 0, DateTimeKind.Utc),
            ActiveMinutes = 60,
            TotalMinutes = 90
        };

        // Tags
        var lasagnaTag1 = new RecipeRecipeTag { Id = 10, RecipeTagId = tag11.Id, RecipeId = lasagna.Id };
        var lasagnaTag2 = new RecipeRecipeTag { Id = 11, RecipeTagId = tag12.Id, RecipeId = lasagna.Id };
        var lasagnaTag3 = new RecipeRecipeTag { Id = 12, RecipeTagId = tag15.Id, RecipeId = lasagna.Id };

        // Lasagna image
        var lasagnaImage1 = new Image { Id = 9, Url = "https://maxreceptstorage.blob.core.windows.net/images/6209d9fa-558f-4035-9e06-862bed8ad5fc.png", FileName = "lasagna_done2.png", RecipeId = lasagna.Id, SortOrder = 0 };
        var lasagnaImage2 = new Image { Id = 10, Url = "https://maxreceptstorage.blob.core.windows.net/images/14ffef0f-a7be-40dc-b738-742f6b1ebbc6.png", FileName = "lasagna_done.png", RecipeId = lasagna.Id, SortOrder = 1 };

        // Lasagna IngredientSets
        var lasagnaMeatSauceSet = new RecipeIngredientSet { Id = 8, RecipeId = lasagna.Id, Title = "Köttfärssås" };
        var lasagnaBechamelSet = new RecipeIngredientSet { Id = 9, RecipeId = lasagna.Id, Title = "Béchamelsås" };
        var lasagnaAssemblySet = new RecipeIngredientSet { Id = 10, RecipeId = lasagna.Id, Title = "Montering" };

        // Lasagna ingredients
        var lasagnaGroundBeef = new IngredientAsIngredient { Id = 35, Quantity = 400, UnitId = gram.Id, IngredientId = groundBeef.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 0 };
        var lasagnaOnion = new IngredientAsIngredient { Id = 36, Quantity = 1, UnitId = pcs.Id, IngredientId = yellowOnion.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 1 };
        var lasagnaCarrot = new IngredientAsIngredient { Id = 37, Quantity = 1, UnitId = pcs.Id, IngredientId = carrot.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 2 };
        var lasagnaCelery = new IngredientAsIngredient { Id = 38, Quantity = 1, UnitId = pcs.Id, IngredientId = celery.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 3 };
        var lasagnaGarlic = new IngredientAsIngredient { Id = 39, Quantity = 2, UnitId = pcs.Id, IngredientId = garlic.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 4 };
        var lasagnaCrushedTomatoes = new IngredientAsIngredient { Id = 40, Quantity = 400, UnitId = gram.Id, IngredientId = crushedTomatoes.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 5 };
        var lasagnaSalt = new IngredientAsIngredient { Id = 41, Quantity = 1, UnitId = teaspoon.Id, IngredientId = salt.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 6 };
        var lasagnaPepper = new IngredientAsIngredient { Id = 42, Quantity = 1, UnitId = teaspoon.Id, IngredientId = pepper.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 7 };
        var lasagnaBayLeaf = new IngredientAsIngredient { Id = 43, Quantity = 1, UnitId = pcs.Id, IngredientId = bayLeaf.Id, RecipeIngredientSetId = lasagnaMeatSauceSet.Id, SortOrder = 8 };

        var lasagnaButter = new IngredientAsIngredient { Id = 44, Quantity = 50, UnitId = gram.Id, IngredientId = butter.Id, RecipeIngredientSetId = lasagnaBechamelSet.Id, SortOrder = 0 };
        var lasagnaFlour = new IngredientAsIngredient { Id = 45, Quantity = 2, UnitId = tablespoon.Id, IngredientId = flour.Id, RecipeIngredientSetId = lasagnaBechamelSet.Id, SortOrder = 1};
        var lasagnaMilk = new IngredientAsIngredient { Id = 46, Quantity = 5, UnitId = deciliter.Id, IngredientId = milk.Id, RecipeIngredientSetId = lasagnaBechamelSet.Id, SortOrder = 2};
        var lasagnaNutmeg = new IngredientAsIngredient { Id = 47, Quantity = 0.5, UnitId = teaspoon.Id, IngredientId = nutmeg.Id, RecipeIngredientSetId = lasagnaBechamelSet.Id, SortOrder = 3};

        var lasagnaSheets2 = new IngredientAsIngredient { Id = 48, Quantity = 12, UnitId = pcs.Id, IngredientId = lasagnaSheets.Id, RecipeIngredientSetId = lasagnaAssemblySet.Id, SortOrder = 0 };
        var lasagnaCheese = new IngredientAsIngredient { Id = 49, Quantity = 2, UnitId = deciliter.Id, IngredientId = cheese.Id, RecipeIngredientSetId = lasagnaAssemblySet.Id, SortOrder = 1 };

        // Lasagna instructions
        var lasagnaMeatInstruction = new Instruction { Id = 8, RecipeId = lasagna.Id, Title = "Köttfärssås" };
        var lasagnaStep1 = new Step { Id = 31, InstructionId = lasagnaMeatInstruction.Id, StepNumber = 1, Text = "Hacka lök, morot, selleri och vitlök så fint du kan. Hetta upp olivolja i en stor stekpanna eller kastrull och fräs grönsakerna på medelvärme tills de blir mjuka och glansiga, cirka 5–7 minuter. Rör om då och då så att inget bränns vid.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/d8491b30-f0d5-448c-9270-02d42b1c5200.png" };
        var lasagnaStep2 = new Step { Id = 32, InstructionId = lasagnaMeatInstruction.Id, StepNumber = 2, Text = "Tillsätt köttfärs och bryn tills den får färg.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/27041598-4a54-451b-ae86-1601267d5d9b.png" };
        var lasagnaStep3 = new Step { Id = 33, InstructionId = lasagnaMeatInstruction.Id, StepNumber = 3, Text = "Häll i krossade tomater tillsammans med lagerblad, salt och peppar. Sänk värmen och låt såsen småputtra utan lock i minst 20 minuter, gärna längre om du har tid, så att smakerna får utvecklas ordentligt. Rör om då och då och tillsätt lite vatten om såsen blir för tjock.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/30af65bb-ddad-4178-9f5c-89984a329d1e.png" };

        var lasagnaBechamelInstruction = new Instruction { Id = 9, RecipeId = lasagna.Id, Title = "Béchamelsås" };
        var lasagnaStep4 = new Step { Id = 34, InstructionId = lasagnaBechamelInstruction.Id, StepNumber = 1, Text = "Smält smör i en kastrull. Tillsätt mjölet och vispa till en slät pasta.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/12a3653e-4245-4fca-a1b1-5df23a580bf3.png" };
        var lasagnaStep5 = new Step { Id = 35, InstructionId = lasagnaBechamelInstruction.Id, StepNumber = 2, Text = "Tillsätt mjölken lite i taget under konstant vispning för att undvika klumpar. Fortsätt vispa medan såsen sjuder på låg värme tills den tjocknar till en krämig konsistens, vilket brukar ta cirka 5–10 minuter. Ha tålamod – det är värt det.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/194d1757-2d90-4fd0-90fc-1d0d2f0616dd.png" };
        var lasagnaStep6 = new Step { Id = 36, InstructionId = lasagnaBechamelInstruction.Id, StepNumber = 3, Text = "Krydda med muskot, salt och peppar. Ställ åt sidan." };

        var lasagnaAssemblyInstruction = new Instruction { Id = 10, RecipeId = lasagna.Id, Title = "Montering & Gratinering" };
        var lasagnaStep7 = new Step { Id = 37, InstructionId = lasagnaAssemblyInstruction.Id, StepNumber = 1, Text = "Börja med ett tunt lager köttfärssås i botten av en ugnsform för att undvika att pastan fastnar. Fortsätt med ett lager lasagneplattor, sedan ett lager béchamelsås, och upprepa tills alla ingredienser är slut. Avsluta med ett generöst lager béchamelsås och toppa med rikligt med riven ost, gärna en blandning av mozzarella och parmesan för extra smak och gratinering.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/285dab55-66e9-4841-8c05-e5de25d50dba.png" };
        var lasagnaStep8 = new Step { Id = 38, InstructionId = lasagnaAssemblyInstruction.Id, StepNumber = 2, Text = "Grädda i mitten av ugnen på 200°C i ca 30 minuter. Låt svalna 10 minuter innan servering.", ImageUrl = "https://maxreceptstorage.blob.core.windows.net/images/1d4af084-a030-4ea0-a4e6-07e5e0f4fea5.png" };

        // Lasagna step ingredients
        var lasagnaStepIngredient1 = new StepRecipeIngredient { Id = 35, StepId = lasagnaStep1.Id, RecipeIngredientId = lasagnaOnion.Id };
        var lasagnaStepIngredient2 = new StepRecipeIngredient { Id = 36, StepId = lasagnaStep1.Id, RecipeIngredientId = lasagnaCarrot.Id };
        var lasagnaStepIngredient3 = new StepRecipeIngredient { Id = 37, StepId = lasagnaStep1.Id, RecipeIngredientId = lasagnaCelery.Id };
        var lasagnaStepIngredient4 = new StepRecipeIngredient { Id = 38, StepId = lasagnaStep1.Id, RecipeIngredientId = lasagnaGarlic.Id };

        var lasagnaStepIngredient5 = new StepRecipeIngredient { Id = 39, StepId = lasagnaStep2.Id, RecipeIngredientId = lasagnaGroundBeef.Id };

        var lasagnaStepIngredient6 = new StepRecipeIngredient { Id = 40, StepId = lasagnaStep3.Id, RecipeIngredientId = lasagnaCrushedTomatoes.Id };
        var lasagnaStepIngredient7 = new StepRecipeIngredient { Id = 41, StepId = lasagnaStep3.Id, RecipeIngredientId = lasagnaSalt.Id };
        var lasagnaStepIngredient8 = new StepRecipeIngredient { Id = 42, StepId = lasagnaStep3.Id, RecipeIngredientId = lasagnaPepper.Id };
        var lasagnaStepIngredient9 = new StepRecipeIngredient { Id = 43, StepId = lasagnaStep3.Id, RecipeIngredientId = lasagnaBayLeaf.Id };

        var lasagnaStepIngredient10 = new StepRecipeIngredient { Id = 44, StepId = lasagnaStep4.Id, RecipeIngredientId = lasagnaButter.Id };
        var lasagnaStepIngredient11 = new StepRecipeIngredient { Id = 45, StepId = lasagnaStep4.Id, RecipeIngredientId = lasagnaFlour.Id };

        var lasagnaStepIngredient12 = new StepRecipeIngredient { Id = 46, StepId = lasagnaStep5.Id, RecipeIngredientId = lasagnaMilk.Id };

        var lasagnaStepIngredient13 = new StepRecipeIngredient { Id = 47, StepId = lasagnaStep6.Id, RecipeIngredientId = lasagnaNutmeg.Id };
        var lasagnaStepIngredient14 = new StepRecipeIngredient { Id = 48, StepId = lasagnaStep6.Id, RecipeIngredientId = lasagnaSalt.Id };
        var lasagnaStepIngredient15 = new StepRecipeIngredient { Id = 49, StepId = lasagnaStep6.Id, RecipeIngredientId = lasagnaPepper.Id };

        var lasagnaStepIngredient16 = new StepRecipeIngredient { Id = 50, StepId = lasagnaStep7.Id, RecipeIngredientId = lasagnaSheets.Id };
        var lasagnaStepIngredient17 = new StepRecipeIngredient { Id = 51, StepId = lasagnaStep7.Id, RecipeIngredientId = lasagnaCheese.Id };

        // Lasagna comments
        var lasagnaComment1 = new Comment
        {
            Id = 10,
            DisplayName = "Anonym",
            UserId = null,
            IpAddress = "82.101.45.88",
            CreatedAtUtc = new DateTime(2025, 4, 21, 18, 22, 12, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = null,
            RecipeId = lasagna.Id,
            Text = "Tog lite extra ost på toppen. Blev så sjukt gott!"
        };
        var lasagnaComment2 = new Comment
        {
            Id = 11,
            DisplayName = user2.UserName,
            UserId = user2.Id,
            IpAddress = "185.212.44.44",
            CreatedAtUtc = new DateTime(2025, 4, 21, 18, 30, 40, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = 10,
            RecipeId = lasagna.Id,
            Text = "Ost är aldrig fel! Jag brukar också köra med mozzarella ibland."
        };
        var lasagnaComment3 = new Comment
        {
            Id = 12,
            DisplayName = user1.UserName,
            UserId = user1.Id,
            IpAddress = "185.212.11.33",
            CreatedAtUtc = new DateTime(2025, 4, 21, 18, 35, 21, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = null,
            RecipeId = lasagna.Id,
            Text = "Béchamelen blev lite rinnig för mig, tror jag kokade den för lite 😅"
        };
        var lasagnaComment4 = new Comment
        {
            Id = 13,
            DisplayName = "Anonym",
            UserId = null,
            IpAddress = "92.44.102.10",
            CreatedAtUtc = new DateTime(2025, 4, 21, 18, 36, 12, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = 12,
            RecipeId = lasagna.Id,
            Text = "Kanske behövde du mer mjöl? Eller mindre mjölk?"
        };
        var lasagnaComment5 = new Comment
        {
            Id = 14,
            DisplayName = "Stefan",
            UserId = null,
            IpAddress = "92.44.102.11",
            CreatedAtUtc = new DateTime(2025, 4, 22, 18, 01, 10, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = null,
            RecipeId = lasagna.Id,
            Text = "Brände mjölken som vanligt..."
        };
        var lasagnaComment6 = new Comment
        {
            Id = 15,
            DisplayName = "Anna-Karin Ingvarsson",
            UserId = null,
            IpAddress = "91.22.101.13",
            CreatedAtUtc = new DateTime(2025, 4, 22, 11, 11, 45, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = 11,
            RecipeId = lasagna.Id,
            Text = "Använder du färsk eller riven mozzarella?"
        };
        var lasagnaComment7 = new Comment
        {
            Id = 16,
            DisplayName = "Lasse från Lomma",
            UserId = null,
            IpAddress = "83.233.122.199",
            CreatedAtUtc = new DateTime(2025, 4, 22, 13, 42, 08, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = null,
            RecipeId = lasagna.Id,
            Text = "Gjorde den här lasagnen till söndagsmiddag med familjen – alla blev helt tysta när de åt, vilket ALDRIG händer annars. Jag bytte ut hälften av köttfärsen mot linser, smög i lite chili, och körde en extra långsam bechamel med muskot. Tio av tio, kommer laga igen!"
        };

        var lasagnaComment8 = new Comment
        {
            Id = 17,
            DisplayName = "Matvraket92",
            UserId = null,
            IpAddress = "188.114.199.201",
            CreatedAtUtc = new DateTime(2025, 4, 22, 14, 18, 59, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = null,
            RecipeId = lasagna.Id,
            Text = "Min katt åt upp en bit jag tappade på golvet och spann i 20 minuter efteråt. Det är betyg nog för mig."
        };
        var lasagnaComment9 = new Comment
        {
            Id = 18,
            DisplayName = user2.UserName,
            UserId = user2.Id,
            IpAddress = "185.212.44.44",
            CreatedAtUtc = new DateTime(2025, 4, 22, 15, 19, 05, DateTimeKind.Utc),
            IsDeleted = false,
            ParentId = 17,
            RecipeId = lasagna.Id,
            Text = "Tolkar det som 6 av 5 stjärnor"
        };
        // Add to DbContext
        modelBuilder.Entity<ApplicationUser>().HasData(user1, user2);

        modelBuilder.Entity<RecipeTag>().HasData(tag1, tag2, tag3, tag4, tag5, tag6, tag7, tag8, tag9, tag10, tag11, tag12, tag13, tag14, tag15, tag16, tag17, tag18, tag19);
        modelBuilder.Entity<RecipeRecipeTag>().HasData(scrambledTag1, scrambledTag2, scrambledTag3,
            pizzaDoughTag1, pizzaDoughTag2, pizzaDoughTag3, pizzaDoughTag4, pizzaDoughTag5, pizzaDoughTag6,
            lasagnaTag1, lasagnaTag2, lasagnaTag3);

        modelBuilder.Entity<Unit>().HasData(
            cup, tablespoon, teaspoon, slice, pinch, pcs,
            kryddmatt, deciliter, liter, gram, kilogram
        );
        modelBuilder.Entity<Ingredient>().HasData(
            pasta, egg, cheese, bacon, butter, salt, pepper, tomatoes, oliveOil, garlic,
            driedBasil, driedOregano, flour, water, yeast, sugar,
            chicken, groundBeef, cream, parmesan, chiliFlakes,
            paprikaPowder, yellowOnion, redBellPepper, soySauce, rice,
            lasagnaSheets, milk, nutmeg, bayLeaf, carrot, celery, crushedTomatoes
        );
        modelBuilder.Entity<IngredientCategory>().HasData(
            dairy, meat, spices, vegetables, other
        );
        modelBuilder.Entity<Step>().HasData(
            scrambledEggsStep1, scrambledEggsStep2, scrambledEggsStep3, scrambledEggsStep4, scrambledEggsStep5,
            carbonaraStep1, carbonaraStep2, carbonaraStep3, carbonaraStep4,
            tomatoSauceStep1, tomatoSauceStep2, tomatoSauceStep3, tomatoSauceStep4,
            pizzaDoughStep1, pizzaDoughStep2, pizzaDoughStep3, pizzaDoughStep4,
            pizzaStep1, pizzaStep2, pizzaStep3, pizzaStep4, pizzaStep5,
            bruschettaStep1, bruschettaStep2, bruschettaStep3, bruschettaStep4,
            garlicBreadStep1, garlicBreadStep2, garlicBreadStep3, garlicBreadStep4,
            lasagnaStep1, lasagnaStep2, lasagnaStep3,
            lasagnaStep4, lasagnaStep5, lasagnaStep6,
            lasagnaStep7, lasagnaStep8
        );
        modelBuilder.Entity<Instruction>().HasData(scrambledEggsInstructions, carbonaraInstructions, pizzaDoughInstructions, tomatoSauceInstructions, pizzaInstructions, bruschettaInstruction, garlicBreadInstruction, lasagnaMeatInstruction, lasagnaBechamelInstruction, lasagnaAssemblyInstruction);
        modelBuilder.Entity<RecipeIngredientSet>().HasData(scrambledIngredientSet, carbonaraIngredientSet, pizzaDoughIngredientSet, tomatoSauceIngredientSet, pizzaIngredientSet, bruschettaIngredientSet1, bruschettaIngredientSet2, lasagnaMeatSauceSet, lasagnaBechamelSet, lasagnaAssemblySet);
        modelBuilder.Entity<IngredientAsIngredient>().HasData(
            scrambledButter, scrambledEgg, scrambledPepper, scrambledSalt,
            carbonaraBacon, carbonaraCheese, carbonaraEgg, carbonaraPasta, carbonaraPepper,
            tomatoSauceDriedBasil, tomatoSauceDriedOregano, tomatoSauceTomatoes, tomatoSauceGarlic, tomatoSauceOliveOil, tomatoSauceSalt, tomatoSauceSugar,
            pizzaDoughFlour, pizzaDoughOliveOil, pizzaDoughSalt, pizzaDoughSugar, pizzaDoughYeast, pizzaDoughWater, pizzaCheese,
            bruschettaBread, bruschettaTomatoes, bruschettaGarlic, bruschettaOliveOil, bruschettaBasil,
            garlicBreadBread, garlicBreadGarlic, garlicBreadButter, garlicBreadCheese,
            lasagnaGroundBeef, lasagnaOnion, lasagnaCarrot, lasagnaCelery, lasagnaGarlic, lasagnaCrushedTomatoes,
            lasagnaSalt, lasagnaPepper, lasagnaBayLeaf,
            lasagnaButter, lasagnaFlour, lasagnaMilk, lasagnaNutmeg,
            lasagnaSheets2, lasagnaCheese
        );
        modelBuilder.Entity<RecipeAsIngredient>().HasData(
            pizzaTomatoSauce, pizzaPizzaDough
        );
        modelBuilder.Entity<Image>().HasData(
            carbonaraImage1, carbonaraImage2,
            scrambledEggsImage1, scrambledEggsImage2, scrambledEggsImage3,
            tomatoSauceImage1,
            pizzaDoughImage1,
            pizzaImage1,
            lasagnaImage1, lasagnaImage2
        );
        modelBuilder.Entity<Recipe>().HasData(scrambledEggs, pastaCarbonara, tomatoSauce, pizzaDough, pizza, bruschettaAndGarlicBread, lasagna);

        modelBuilder.Entity<StepRecipeIngredient>().HasData(
            scrambledEggsStepIngredient1, scrambledEggsStepIngredient2, scrambledEggsStepIngredient3, scrambledEggsStepIngredient4,
            carbonaraStepIngredient1, carbonaraStepIngredient2, carbonaraStepIngredient3, carbonaraStepIngredient4, carbonaraStepIngredient5,
            tomatoSauceStepIngredient1, tomatoSauceStepIngredient2, tomatoSauceStepIngredient3, tomatoSauceStepIngredient4, tomatoSauceStepIngredient5, tomatoSauceStepIngredient6, tomatoSauceStepIngredient7,
            pizzaDoughStepIngredient1, pizzaDoughStepIngredient2, pizzaDoughStepIngredient3, pizzaDoughStepIngredient4, pizzaDoughStepIngredient5, pizzaDoughStepIngredient6,
            pizzaStepIngredient1, pizzaStepIngredient2, pizzaStepIngredient3,
            bruschettaStepIngredient1, bruschettaStepIngredient2, bruschettaStepIngredient3, bruschettaStepIngredient4, bruschettaStepIngredient5,
            garlicBreadStepIngredient1, garlicBreadStepIngredient2, garlicBreadStepIngredient3, garlicBreadStepIngredient4,
            lasagnaStepIngredient1, lasagnaStepIngredient2, lasagnaStepIngredient3, lasagnaStepIngredient4,
            lasagnaStepIngredient5, lasagnaStepIngredient6, lasagnaStepIngredient7, lasagnaStepIngredient8, lasagnaStepIngredient9,
            lasagnaStepIngredient10, lasagnaStepIngredient11, lasagnaStepIngredient12, lasagnaStepIngredient13, lasagnaStepIngredient14, lasagnaStepIngredient15,
            lasagnaStepIngredient16, lasagnaStepIngredient17
        );
        modelBuilder.Entity<Comment>().HasData(
            scrambledEggsComment1,
            scrambledEggsComment2, scrambledEggsComment3, scrambledEggsComment4, scrambledEggsComment5, scrambledEggsComment6, scrambledEggsComment7, scrambledEggsComment8, bruschettaComment1,
            lasagnaComment1, lasagnaComment2, lasagnaComment3, lasagnaComment4, lasagnaComment5, lasagnaComment6, lasagnaComment7, lasagnaComment8, lasagnaComment9
        );
    }
}
