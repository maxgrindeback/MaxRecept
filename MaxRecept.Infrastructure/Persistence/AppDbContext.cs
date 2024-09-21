using MaxRecept.Infrastructure.Persistence.Entities;
using MaxRecept.Infrastructure.SeedData;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){ }

    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<RecipeAsIngredient> RecipeAsIngredients { get; set; }
    public DbSet<IngredientAsIngredient> IngredientAsIngredients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //modelBuilder.Entity<RecipeAsIngredient>()
        //    .HasOne(rai => rai.UsedRecipe)
        //    .WithMany()
        //    //.HasForeignKey(rai => rai.UsedRecipeId)
        //    .OnDelete(DeleteBehavior.NoAction);



        // Add cascade on delete behaviour
        //modelBuilder.Entity<Recipe>()
        //    .HasOne(r => r.Instruction)
        //    .WithOne(i => i.Recipe)
        //    .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder.Entity<Recipe>()
        //    .HasMany(r => r.Ingredients)
        //    .WithOne(i => i.Recipe)
        //    .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder.Entity<Recipe>()
        //    .HasMany(r => r.Images)
        //    .WithOne(i => i.Recipe)
        //    .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder.Entity<Instruction>()
        //    .HasMany(i => i.Steps)
        //    .WithOne(s => s.Instruction)
        //    .OnDelete(DeleteBehavior.NoAction);

        //modelBuilder.Entity<RecipeIngredient>()
        //    .HasOne(ri => ri.Recipe)
        //    .WithMany(r => r.Ingredients)
        //    .OnDelete(DeleteBehavior.NoAction);


        modelBuilder.Entity<IngredientAsIngredient>()
        .HasOne(iai => iai.Ingredient)
        .WithMany()
        .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RecipeAsIngredient>()
            .HasOne(rai => rai.UsedRecipe)
            .WithMany()
            .HasForeignKey(rai => rai.UsedRecipeId)//////??
            .OnDelete(DeleteBehavior.NoAction);


        //Lägg tillbaks om seeddata inte används:

        //modelBuilder.Entity<Step>()
        //.HasMany(t => t.RecipeIngredients)
        //.WithMany(s => s.Steps)
        //.UsingEntity<Dictionary<string, object>>(
        //    "RecipeIngredientStep",
        //    x => x.HasOne<RecipeIngredient>().WithMany().OnDelete(DeleteBehavior.Cascade),
        //    x => x.HasOne<Step>().WithMany().OnDelete(DeleteBehavior.ClientCascade)
        //);

        // Seed database with recipe data
        SeedRecipes.Seed(modelBuilder);
    }
}