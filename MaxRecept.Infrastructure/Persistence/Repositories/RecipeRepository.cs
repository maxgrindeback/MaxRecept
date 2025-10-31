using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using MaxRecept.Infrastructure.Persistence.Repositories.Utilities;
using Microsoft.EntityFrameworkCore;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : IRecipeRepository
{
    public async Task<RecipeDto?> GetRecipeByIdAsync(int id, string? userId)
    {
		await using var context = contextFactory.CreateDbContext();

        var entity = await context.Recipes.Where(t => t.Id == id)
            .Include(t => t.Images.OrderBy(t => t.SortOrder))
            .Include(t => t.RecipeNotes.Where(t => userId != null && t.UserId == userId))
            .Include(t => t.RecipeRecipeTags)
                .ThenInclude(t => t.RecipeTag)
            .FirstOrDefaultAsync();

        var dto = entity?.Adapt<RecipeDto>();

        return dto;
    }

    public async Task<RecipeDto?> GetEditRecipeByIdAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();

        var query = context.Recipes.Where(t => t.Id == id)
            .Include(t => t.RecipeIngredientSets)
                .ThenInclude(t => t.RecipeIngredients.OrderBy(t => t.SortOrder))
                    .ThenInclude(t => t.Unit)
            .Include(t => t.Instructions)
                .ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
                    .ThenInclude(t => t.StepRecipeIngredients)
            .Include(t => t.Images.OrderBy(t => t.SortOrder))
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

        var dto = entity?.Adapt<RecipeDto>();
        return dto;
    }

    public async Task SaveRecipeAsync(RecipeDto dto, string? userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        await using var context = contextFactory.CreateDbContext();

        var entity = await context.Recipes
            .Include(r => r.RecipeIngredientSets).ThenInclude(s => s.RecipeIngredients)
            .Include(r => r.Instructions).ThenInclude(i => i.Steps)
            .Include(r => r.Images)
            .Include(r => r.RecipeRecipeTags)
            .FirstOrDefaultAsync(r => r.Id == dto.Id);

        if (entity == null)
        {
            entity = new Recipe
            {
                CreatedByUserId = userId
            };
            context.Recipes.Add(entity);
        }
        else
        {
            if(entity.CreatedByUserId != userId)
            {
                return; // TODO feedback
            }
        }

        // Update simple fields
        dto.Adapt(entity);

        // Sync RecipeIngredientSets
        entity.RecipeIngredientSets.Sync(
            dto.RecipeIngredientSets.Select(dtoSet =>
            {
                var set = new RecipeIngredientSet
                {
                    Id = dtoSet.Id,
                    Title = dtoSet.Title,
                    // other props
                    RecipeIngredients = dtoSet.RecipeIngredients.Select(riDto =>
                    {
                        RecipeIngredient ing;
                        if (riDto is IngredientAsIngredientDto ingDto)
                            ing = new IngredientAsIngredient { Id = ingDto.Id, IngredientId = ingDto.Ingredient.Id };
                        else if (riDto is RecipeAsIngredientDto recipeDto)
                            ing = new RecipeAsIngredient { Id = recipeDto.Id, UsedRecipeId = recipeDto.UsedRecipe.Id };
                        else
                            throw new InvalidOperationException("Unknown recipe ingredient type.");

                        ing.Quantity = riDto.Quantity;
                        ing.UnitId = riDto.Unit.Id;
                        ing.SortOrder = riDto.SortOrder;

                        return ing;
                    }).ToList()
                };

                return set;
            }).ToList(),
            s => s.Id,
            (existing, updated) =>
            {
                existing.Title = updated.Title;

                existing.RecipeIngredients.Sync(
                    updated.RecipeIngredients,
                    i => i.Id,
                    (existingIng, updatedIng) =>
                    {
                        existingIng.Quantity = updatedIng.Quantity;
                        existingIng.UnitId = updatedIng.UnitId;
                        existingIng.SortOrder = updatedIng.SortOrder;

                        // Copy type-specific foreign keys
                        if (existingIng is IngredientAsIngredient existingIai && updatedIng is IngredientAsIngredient updatedIai)
                        {
                            existingIai.IngredientId = updatedIai.IngredientId;
                        }
                        else if (existingIng is RecipeAsIngredient existingRai && updatedIng is RecipeAsIngredient updatedRai)
                        {
                            existingRai.UsedRecipeId = updatedRai.UsedRecipeId;
                        }
                    });
            });

        // Sync Instructions
        entity.Instructions.Sync(
            dto.Instructions.Adapt<List<Instruction>>(),
            i => i.Id,
            (existing, updated) =>
            {
                existing.Title = updated.Title;

                existing.Steps.Sync(
                    updated.Steps,
                    s => s.Id,
                    (existingStep, updatedStep) =>
                    {
                        existingStep.StepNumber = updatedStep.StepNumber;
                        existingStep.Text = updatedStep.Text;
                        existingStep.ImageUrl = updatedStep.ImageUrl;

                        existingStep.StepRecipeIngredients.Sync(
                            updatedStep.StepRecipeIngredients,
                            sri => sri.RecipeIngredientId,
                            (existingSRI, updatedSRI) =>
                            {
                                existingSRI.RecipeIngredientId = updatedSRI.RecipeIngredientId;
                            });
                    });
            });

        // Sync Tags
        entity.RecipeRecipeTags.Sync(
            dto.RecipeTags.Select(tag => new RecipeRecipeTag
            {
                RecipeTagId = tag.Id
            }).ToList(),
            t => t.RecipeTagId,
            (existing, updated) =>
            {
                existing.RecipeTagId = updated.RecipeTagId; // not really needed since same id but included for clarity
            });

        // Sync Images
        entity.Images.Sync(
            dto.Images.Adapt<List<Image>>(),
            img => img.Url, // Assuming Url is unique TODO ändra
            (existing, updated) => { existing.SortOrder = updated.SortOrder; });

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
            .Include(t => t.Images.OrderBy(t => t.SortOrder))
            .Include(t => t.Ratings)
            .Include(t => t.CreatedByUser)
            .Include(t => t.RecipeRecipeTags)
                .ThenInclude(t => t.RecipeTag)
            .AsSplitQuery();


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