using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class RecipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory, AuthenticationStateProvider authenticationStateProvider) : IRecipeRepository
{
    public async Task<Domain.Models.ViewRecipe?> GetRecipeByIdAsync(int id)
    {
		await using var context = contextFactory.CreateDbContext();
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

		var query = context.Recipes.Where(t => t.Id == id)
			.Include(t => t.RecipeIngredientSets)
				.ThenInclude(t => t.RecipeIngredients)
					.ThenInclude(t => t.Unit)
			.Include(t => t.Instructions)
				.ThenInclude(t => t.Steps.OrderBy(t => t.StepNumber))
					.ThenInclude(t => t.StepRecipeIngredients)
			.Include(t => t.Images)
			.Include(t => t.CreatedByUser)
			.Include(t => t.Ratings)
			.Include(t => t.RecipeNotes.Where(t => t.UserId == userId))
            .Include(t => t.RecipeRecipeTags)
                .ThenInclude(t => t.RecipeTag)
            .Include(t => t.Comments)
            .AsSplitQuery();

		// Include notes if logged in
        if (userId != null)
        {
            query = query.Include(t => t.RecipeNotes.Where(t => t.UserId == userId));
        }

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

        var model = entity == null ? null : entity.Adapt<Domain.Models.ViewRecipe>();

        if (model != null && entity != null)
        {
            var createdByUserId = entity.CreatedByUserId;

            // Get all recipes created by the user
            var userRecipes = await context.Recipes
                .Where(r => r.CreatedByUserId == createdByUserId)
                .ToListAsync();

            model.CreatedByUser.NumberOfRecipes = userRecipes.Count;

            // Get all ratings (1-5) for those recipes
            var validRatings = await context.Rating
                .Where(r => r.Recipe.CreatedByUserId == createdByUserId && r.Value >= 1 && r.Value <= 5)
                .ToListAsync();

            model.CreatedByUser.NumberOfRatings = validRatings.Count;
            model.CreatedByUser.AverageRating = (decimal)(validRatings.Any()
                ? validRatings.Average(r => r.Value)
                : 0);

            model.Comments = BuildCommentTree(entity.Comments.ToList());
        }


        return model;
    }

    public async Task<Domain.Models.EditRecipe?> GetEditRecipeByIdAsync(int id)
    {
        await using var context = contextFactory.CreateDbContext();
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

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

        var model = entity == null ? null : entity.Adapt<Domain.Models.EditRecipe>();
        return model;
    }

    private List<Domain.Models.Comment> BuildCommentTree(List<Comment> flatComments)
    {
        // Step 1: Manually map each entity to the domain model (no Replies filled yet)
        var domainLookup = flatComments.ToDictionary(
            c => c.Id,
            c => new Domain.Models.Comment
            {
                Id = c.Id,
                ParentId = c.ParentId,
                UserId = c.UserId,
                CreatedAtUtc = c.CreatedAtUtc,
                IsDeleted = c.IsDeleted,
                Text = c.Text,
                DisplayName = c.DisplayName,
                Replies = new List<Domain.Models.Comment>()
            });

        var topLevelComments = new List<Domain.Models.Comment>();

        // Step 2: Assign children to parents
        foreach (var domainComment in domainLookup.Values)
        {
            if (domainComment.ParentId.HasValue && domainLookup.TryGetValue(domainComment.ParentId.Value, out var parent))
            {
                parent.Replies.Add(domainComment);
            }
            else
            {
                topLevelComments.Add(domainComment);
            }
        }

        return topLevelComments;
    }


    public async Task UpdateRecipeAsync(Domain.Models.EditRecipe model)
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

	public async Task AddRecipeAsync(Domain.Models.EditRecipe model)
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

	public async Task<Domain.Models.Unit?> GetUnitByIdAsync(int id)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Units
			.FirstOrDefaultAsync(t => t.Id == id);

		var model = entity == null ? null : entity.Adapt<Domain.Models.Unit>();
		return model;
	}
	
	public async Task<Domain.Models.Ingredient?> GetIngredientByIdAsync(int id)
	{
		await using var context = contextFactory.CreateDbContext();

		var entity = await context.Ingredients
			.FirstOrDefaultAsync(t => t.Id == id);

		var model = entity == null ? null : entity.Adapt<Domain.Models.Ingredient>();
		return model;
	}

	public async Task<IEnumerable<AutocompleteOption>> IngredientAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
        //var options = await context.Ingredients
        //	.Where(t => t.Name.ToLower().Contains(term.ToLower()))
        //	.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name, null))
        //	.ToListAsync();

        var options = await context.Ingredients
    .Where(t => t.Name.ToLower().Contains(term.ToLower()))
    .Select(t => new AutocompleteOption(
        t.Id.ToString(),
        t.Name,
        t.Name.ToLower().Contains("bacon") || t.Name.ToLower().Contains("egg") || t.Name.ToLower().Contains("flour") || t.Name.ToLower().Contains("sugar") ? "Meat" : "Dairy"
    ))
    .ToListAsync();

        return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeTagAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.RecipeTags
			.Where(t => t.TagName != null)
			.Where(t => t.TagName!.ToLower().Contains(term))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.TagName!, null))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> RecipeAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Recipes
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name, null))
			.ToListAsync();

		return options;
	}
    
    public async Task<IEnumerable<AutocompleteOption>> UnitAutocompleteAsync(string term)
	{
		await using var context = contextFactory.CreateDbContext();
		var options = await context.Units
			.Where(t => t.Name.ToLower().Contains(term.ToLower()))
			.Select(t => new AutocompleteOption(t.Id.ToString(), t.Name, null))
			.ToListAsync();

		return options;
	}

    public async Task<IEnumerable<AutocompleteOption>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds)
    {
        await using var context = contextFactory.CreateDbContext();

        var options = await context.Ingredients
            .Where(t => ingredientIds.Contains(t.Id))
            .Select(t => new AutocompleteOption(t.Id.ToString(), t.Name, null))
            .ToListAsync();

        return options;
    }
    
    public async Task<IEnumerable<AutocompleteOption>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds)
    {
        await using var context = contextFactory.CreateDbContext();

        var options = await context.RecipeTags
            .Where(t => recipeTagIds.Contains(t.Id))
            .Select(t => new AutocompleteOption(t.Id.ToString(), t.TagName ?? "", null))
            .ToListAsync();

        return options;
    }

    /// <summary>
    /// Adds a relation between a user and a recipe, indicating that the user liked the recipe.
    /// </summary>
    /// <param name="recipeId">Id of the recipe.</param>
    /// <param name="userId">Id of the user.</param>
    public void LikeRecipe(int recipeId, string userId)
	{
		using var context = contextFactory.CreateDbContext();
		var entity = new UserRecipe
		{
			RecipeId = recipeId,
			UserId = userId
		};

		context.UserRecipes.Add(entity);
		context.SaveChanges();
	}

	/// <summary>
	/// Removes a relation between a user and a recipe, indicating that the user no longer likes the recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		using var context = contextFactory.CreateDbContext();
		var entity = context.UserRecipes.FirstOrDefault(t => t.RecipeId == recipeId && t.UserId == userId);

		if (entity != null)
		{
			context.UserRecipes.Remove(entity);
			context.SaveChanges();
		}
	}

	/// <summary>
	/// Checks if a user has liked a recipe.
	/// </summary>
	/// <param name="recipeId">Id of the recipe.</param>
	/// <param name="userId">Id of the user.</param>
	/// <returns>true if user has liked the recipe.</returns>
	public async Task<bool> HasLikedRecipeAsync(int recipeId, string userId)
	{
		await using var context = contextFactory.CreateDbContext();
		var res = await context.UserRecipes.Where(t => t.RecipeId == recipeId && t.UserId == userId)
			.AnyAsync();

		return res;
	}

	public async Task<IEnumerable<Domain.Models.RecipeSearchResult>> FilterRecipesAsync(RecipeFilterParams recipeFilterParams)
	{
		await using var context = contextFactory.CreateDbContext();
		var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
		var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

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


        return recipes.Adapt<IEnumerable<Domain.Models.RecipeSearchResult>>();
	}
	public async Task<IEnumerable<Domain.Models.Unit>> GetUnitsWithUnitTypeAsync(UnitType unitType)
	{
		await using var context = contextFactory.CreateDbContext();
		var entities = await context.Units.Where(t => t.Type == unitType)
			.ToListAsync();

		return entities.Adapt<IEnumerable<Domain.Models.Unit>>();
	}

    public void RateRecipe(int recipeId, int value, string? userId = null, int? ratingToReplace = null)
    {
        using var context = contextFactory.CreateDbContext();

		Rating? existingRating = null;

        if (userId == null)
		{
			if (ratingToReplace != null && ratingToReplace >= 1 && ratingToReplace <= 5)
			{
				// Not logged in and user has changed a previous rating. We'll just grab the first matching rating and change it
				existingRating = context.Rating.FirstOrDefault(r => r.RecipeId == recipeId && r.UserId == null && r.Value == ratingToReplace);
			}
		}
		else
		{
			// Logged in
			existingRating = context.Rating.FirstOrDefault(r => r.RecipeId == recipeId && r.UserId == userId);
		}

        if (existingRating != null)
        {
            existingRating.Value = value;
        }
        else
        {
            var entity = new Rating
            {
                RecipeId = recipeId,
                UserId = userId,
                Value = value
            };

            context.Rating.Add(entity);
        }
        context.SaveChanges();
    }
	public void AddNoteToRecipe(int recipeId, string note, string? userId = null)
    {
        if (userId == null)
        {
            throw new ArgumentException("UserId is required to add a note.");
        }

        using var context = contextFactory.CreateDbContext();

        // Look for an existing note from this user for this recipe
        var existingNote = context.RecipeNotes
            .FirstOrDefault(rn => rn.RecipeId == recipeId && rn.UserId == userId);

        if (existingNote != null)
        {
            existingNote.Note = note;

			if(note == "")
			{
				context.RecipeNotes.Remove(existingNote);
			}
        }
        else
        {
            var newNote = new RecipeNote
            {
                RecipeId = recipeId,
                UserId = userId,
                Note = note
            };

            context.RecipeNotes.Add(newNote);
        }

        context.SaveChanges();
    }

    public void AddCommentToRecipe(Domain.Models.Comment comment, int recipeId)
    {
        using var context = contextFactory.CreateDbContext();

        var newComment = comment.Adapt<Comment>();
        newComment.RecipeId = recipeId;
        context.Comments.Add(newComment);

        context.SaveChanges();
    }

    public async Task<RecipeRating> GetRecipeRating(int recipeId)
    {
        using var context = contextFactory.CreateDbContext();
        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = authState.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = context.Rating
            .Where(t => t.RecipeId == recipeId && t.Value >= 1 && t.Value <= 5)
            .GroupBy(t => t.RecipeId)
            .Select(g => new
            {
                Rating = g.Average(t => t.Value),
                NumberOfRatings = g.Count(),
                UserRating = g.Where(t => t.UserId == userId).Select(t => t.Value).FirstOrDefault()
            })
            .FirstOrDefault();

        var recipeRating = new RecipeRating
        {
            Rating = query?.Rating ?? 0,
            NumberOfRatings = query?.NumberOfRatings ?? 0,
            UserRating = query?.UserRating ?? 0
        };

        return recipeRating;
    }
}