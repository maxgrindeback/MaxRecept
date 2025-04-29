using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : IRecipeRepository
{
    public async Task<ViewRecipeDto?> GetRecipeByIdAsync(int id, string? userId)
    {
		await using var context = contextFactory.CreateDbContext();

        var entity = await context.Recipes.Where(t => t.Id == id)
            .Include(t => t.Images)
            .Include(t => t.RecipeNotes.Where(t => userId != null && t.UserId == userId))
            .Include(t => t.RecipeRecipeTags)
                .ThenInclude(t => t.RecipeTag)
            .FirstOrDefaultAsync();

        var model = entity?.Adapt<ViewRecipeDto>();

        return model;
    }

    public async Task<EditRecipeDto?> GetEditRecipeByIdAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        var query = context.Recipes.Where(t => t.Id == id)
            .Include(t => t.RecipeIngredientSets)
                .ThenInclude(t => t.RecipeIngredients)
                    .ThenInclude(t => t.Unit)
            .Include(t => t.Instructions)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images)
            .Include(t => t.CreatedByUser)
            .Include(t => t.RecipeRecipeTags)
                .ThenInclude(t => t.RecipeTag)
            .AsSplitQuery();

        var entity = await query.FirstOrDefaultAsync();

        // Loading derived entities
        if (entity != null)
        {
            foreach (var ingredientSet in entity.RecipeIngredientSets)
            {
                context.Entry(ingredientSet)
                    .Collection(t => t.RecipeIngredients)
                    .Query()
                    .OfType<IngredientAsIngredient>()
                    .Include(t => t.Ingredient)
                    .Load();

                context.Entry(ingredientSet)
                    .Collection(t => t.RecipeIngredients)
                    .Query()
                    .OfType<RecipeAsIngredient>()
                    .Include(t => t.UsedRecipe)
                    .Load();
            }
        }

        var model = entity?.Adapt<EditRecipeDto>();
        return model;
    }


    public async Task UpdateRecipeAsync(EditRecipeDto model)
    {
        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Recipes.Where(t => t.Id == model.Id)
			.AsNoTracking()
			.Include(t => t.RecipeIngredientSets)
				.ThenInclude(t => t.RecipeIngredients)
					.ThenInclude(t => t.Unit)
            .Include(t => t.Instructions)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images)
            .Include(t => t.CreatedByUser)
            .AsSplitQuery()
            .FirstOrDefaultAsync();

        // Loading derived entities
        if (entity != null)
        {
			foreach(var set in entity.RecipeIngredientSets)
			{
				context.Entry(set)
					.Collection(t => t.RecipeIngredients)
					.Query()
					.OfType<IngredientAsIngredient>()
					.Include(t => t.Ingredient)
					.Load();

				context.Entry(set)
					.Collection(t => t.RecipeIngredients)
					.Query()
					.OfType<RecipeAsIngredient>()
					.Include(t => t.UsedRecipe)
					.Load();
			}
        }
        if (entity == null)
        {
            throw new InvalidOperationException("Recipe not found.");
        }

		model.Adapt(entity);
		context.Recipes.Attach(entity);

		// Mark everything as modified
		context.Entry(entity).State = EntityState.Modified;
        foreach (var ingredientSet in entity.RecipeIngredientSets)
        {
            foreach (var ri in ingredientSet.RecipeIngredients
                .Where(ri => model.RecipeIngredientSets
                    .SelectMany(set => set.RecipeIngredients)
                    .Any(mri => mri.Id == ri.Id)))
            {
                context.Entry(ri).State = EntityState.Modified;
                if (ri.Unit != null)
                {
                    context.Entry(ri.Unit).State = EntityState.Modified;
                }
            }
        }

        entity.Instructions
			.Where(instr => model.Instructions.Any(mInstr => mInstr.Id == instr.Id))
            .ToList()
            .ForEach(instr =>
            {
                context.Entry(instr).State = EntityState.Modified;
                instr.Steps
                    .Where(step => model.Instructions
                        .FirstOrDefault(mInstr => mInstr.Id == instr.Id)?
                        .Steps.Any(ms => ms.StepNumber == step.StepNumber) == true)
                    .ToList()
                    .ForEach(step => context.Entry(step).State = EntityState.Modified);
            });

        entity.Images
			.Where(img => model.Images.Any(mi => mi.Url == img.Url))
			.ToList()
			.ForEach(img => context.Entry(img).State = EntityState.Modified);

		// Save
		await context.SaveChangesAsync();
    }

	public async Task AddRecipeAsync(EditRecipeDto model)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = model.Adapt<Recipe>();

        if (entity.RecipeIngredientSets != null)
        {
            foreach (var set in entity.RecipeIngredientSets)
            {
                foreach (var ingredient in set.RecipeIngredients)
                {
                    if (ingredient.Unit != null)
                    {
                        context.Entry(ingredient.Unit).State = EntityState.Unchanged;
                    }

                    if (ingredient is IngredientAsIngredient ingredientAsIngredient)
                    {
                        context.Entry(ingredientAsIngredient.Ingredient).State = EntityState.Unchanged;
                    }
                    else if (ingredient is RecipeAsIngredient recipeAsIngredient)
                    {
                        context.Entry(recipeAsIngredient.UsedRecipe).State = EntityState.Unchanged;
                    }
                }
            }
        }

		if (entity.Images != null)
		{
			foreach (var image in entity.Images)
			{
				context.Entry(image).State = EntityState.Added;
			}
		}

		if (entity.CreatedByUser != null)
		{
			context.Entry(entity.CreatedByUser).State = EntityState.Unchanged;
		}

		context.Recipes.Add(entity);

		// Save
		await context.SaveChangesAsync();
	}
    
    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Recipes
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOptionDto(t.Id.ToString(), t.Name, null))
			.ToListAsync();

		return options;
	}

	public async Task<IEnumerable<RecipeSearchResultDto>> FilterRecipesAsync(RecipeFilterParamsDto recipeFilterParams, string? userId)
	{
		await using var context = contextFactory.CreateDbContext();

        // Filter Recipes
        IQueryable<Recipe> recipes = context.Recipes
            .Where(r => string.IsNullOrWhiteSpace(recipeFilterParams.Query) || r.Name.ToLower().Contains(recipeFilterParams.Query.ToLower()))
            .Where(r => !recipeFilterParams.OnlyLiked || context.UserRecipes.Any(ur => ur.UserId == userId && ur.RecipeId == r.Id))
            .Where(t => !recipeFilterParams.RecipeTagIds.Any() || t.RecipeRecipeTags.Any(t => recipeFilterParams.RecipeTagIds.Contains(t.RecipeTagId)))
            .Where(r => !recipeFilterParams.IngredientIds.Any()
                    || (recipeFilterParams.MatchAllIngredients
                        ? recipeFilterParams.IngredientIds.All(selectedId =>
                            r.RecipeIngredientSets
                                .SelectMany(set => set.RecipeIngredients)
                                .OfType<IngredientAsIngredient>()
                                .Any(ri => ri.IngredientId == selectedId))
                        : r.RecipeIngredientSets
                            .SelectMany(set => set.RecipeIngredients)
                            .OfType<IngredientAsIngredient>()
                            .Any(ri => recipeFilterParams.IngredientIds.Contains(ri.IngredientId))))
            .Include(t => t.Images)
            .Include(t => t.Ratings);


        // Sorting
        switch (recipeFilterParams.SortBy)
        {
            case (int)SortByValues.Name:
                recipes = recipeFilterParams.SortOrder == (int)SortOrderValues.Desc
                    ? recipes.OrderByDescending(r => r.Name)
                    : recipes.OrderBy(r => r.Name);
                break;

            case (int)SortByValues.DateCreated:
                recipes = recipeFilterParams.SortOrder == (int)SortOrderValues.Desc
                    ? recipes.OrderByDescending(r => r.CreatedDateUtc)
                    : recipes.OrderBy(r => r.CreatedDateUtc);
                break;

            case (int)SortByValues.DateModified:
                recipes = recipeFilterParams.SortOrder == (int)SortOrderValues.Desc
                    ? recipes.OrderByDescending(r => r.ModifiedDateUtc)
                    : recipes.OrderBy(r => r.ModifiedDateUtc);
                break;

            case (int)SortByValues.Rating:
                recipes = recipeFilterParams.SortOrder == (int)SortOrderValues.Desc
                    ? recipes.OrderByDescending(r =>
                        r.Ratings.Where(rating => rating.Value >= 1 && rating.Value <= 5).Any()
                            ? r.Ratings.Where(rating => rating.Value >= 1 && rating.Value <= 5).Average(rating => (double?)rating.Value) ?? 0
                            : 0)
                    : recipes.OrderBy(r =>
                        r.Ratings.Where(rating => rating.Value >= 1 && rating.Value <= 5).Any()
                            ? r.Ratings.Where(rating => rating.Value >= 1 && rating.Value <= 5).Average(rating => (double?)rating.Value) ?? 0
                            : 0);
                break;

            default:
                recipes = recipes.OrderBy(r => r.Name);
                break;
        }


        return recipes.Adapt<IEnumerable<RecipeSearchResultDto>>();
	}
}