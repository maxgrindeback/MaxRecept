using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using MaxRecept.Infrastructure.SeedData;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<RecipeIngredientSet> RecipeIngredientSets { get; set; }
    public DbSet<RecipeAsIngredient> RecipeAsIngredients { get; set; }
    public DbSet<IngredientAsIngredient> IngredientAsIngredients { get; set; }
    public DbSet<UserRecipe> UserRecipes { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<RecipeNote> RecipeNotes { get; set; }
    public DbSet<RecipeTag> RecipeTags { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<IngredientCategory> IngredientCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ingredient inheritance
        modelBuilder.Entity<RecipeIngredient>()
            .HasDiscriminator<string>("RecipeIngredientType")
            .HasValue<IngredientAsIngredient>("IngredientAsIngredient")
            .HasValue<RecipeAsIngredient>("RecipeAsIngredient");

        modelBuilder.Entity<RecipeAsIngredient>()
            .HasOne(t => t.UsedRecipe)
            .WithMany()
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<IngredientAsIngredient>()
            .HasOne(t => t.Ingredient)
            .WithMany()
            .HasForeignKey(t => t.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(t => t.Unit)
            .WithMany()
            .HasForeignKey(t => t.UnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecipeRecipeTag>()
            .HasOne(t => t.RecipeTag)
            .WithMany()
            .HasForeignKey(t => t.RecipeTagId)
            .OnDelete(DeleteBehavior.Restrict);

        // Don't delete user when deleting recipe
        modelBuilder.Entity<Recipe>()
			.HasOne(t => t.CreatedByUser)
			.WithMany()
			.HasForeignKey(t => t.CreatedByUserId)
			.OnDelete(DeleteBehavior.NoAction);

		// Seed database with recipe data
		SeedRecipes.Seed(modelBuilder);
    }
}