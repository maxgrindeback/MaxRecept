using MaxRecept.Application.Common;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RecipeService(IRecipeRepository recipeRepository, IIngredientRepository ingredientRepository, IInstructionRepository instructionRepository, IIdentityService identityService) : IRecipeService
{
    private readonly IRecipeRepository _recipeRepository = recipeRepository;
    private readonly IIngredientRepository _ingredientRepository = ingredientRepository;
    private readonly IInstructionRepository _instructionRepository = instructionRepository;
    private readonly IIdentityService _identityService = identityService;

    public async Task<ViewRecipeDto> GetRecipeByIdAsync(int id)
    {
        var userId = await _identityService.GetUserIdAsync();
        var model = await _recipeRepository.GetRecipeByIdAsync(id, userId);

        //if (model == null) kommer inte ihåg varför jag kommenterade bort det
        //{
        //	throw new NotFoundException($"Recipe with ID {id} not found.");
        //}

        model.RecipeIngredientSets = (await _ingredientRepository.GetRecipeIngredientSetsByRecipeIdAsync(id)).ToList();
        model.Instructions = (await _instructionRepository.GetInstructionsByRecipeIdAsync(id)).ToList();

        // Placeholder image if no image has been uploaded. Kanske ska skötas av blazor istället
        if (!model.Images.Any())
		{
			model.Images.Add(new ImageDto { Id = -1, Url = "no-image.jpg" });
		}

		return model;
    }

    public async Task<EditRecipeDto> GetEditRecipeByIdAsync(int id)
    {
        var model = await _recipeRepository.GetEditRecipeByIdAsync(id);
        return model;
    }

    public async Task UpdateRecipeAsync(EditRecipeDto model)
    {
        model.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.UpdateRecipeAsync(model);
    }
	
	public async Task AddRecipeAsync(EditRecipeDto model)
    {
        model.CreatedDateUtc = DateTime.UtcNow;
        await _recipeRepository.AddRecipeAsync(model);
    }

	public async Task<UnitDto?> GetUnitByIdAsync(int id)
	{
		var model = await _recipeRepository.GetUnitByIdAsync(id);
		return model;
	}
	
	public async Task<IngredientDto?> GetIngredientByIdAsync(int id)
	{
		var model = await _recipeRepository.GetIngredientByIdAsync(id);
		return model;
	}

	public async Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocomplete(string term)
    {
        var dto = await _recipeRepository.IngredientAutocompleteAsync(term);
        return dto;
    }
    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocomplete(string term)
    {
        var dto = await _recipeRepository.RecipeTagAutocompleteAsync(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term)
    {
        var dto = await _recipeRepository.RecipeAutocompleteAsync(term);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOptionDto>> UnitAutocomplete(string term)
    {
        var dto = await _recipeRepository.UnitAutocompleteAsync(term);
        return dto;
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds)
    {
        var dto = await _recipeRepository.GetIngredientAutocompleteOptionsFromIngredientIds(ingredientIds);
        return dto;
    }
    
    public async Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds)
    {
        var dto = await _recipeRepository.GetRecipeTagAutocompleteOptionsFromRecipeTagIds(recipeTagIds);
        return dto;
    }

    public void LikeRecipe(int recipeId, string userId)
	{
		_recipeRepository.LikeRecipe(recipeId, userId);
	}
	public void RemoveLikeFromRecipe(int recipeId, string userId)
	{
		_recipeRepository.RemoveLikeFromRecipe(recipeId, userId);
	}
	public async Task<bool> HasLikedRecipe(int recipeId, string userId)
	{
		var res = await _recipeRepository.HasLikedRecipeAsync(recipeId, userId);
		return res;
	}
	public async Task<IEnumerable<RecipeSearchResultDto>> FilterRecipes(RecipeFilterParamsDto recipeFilterParams)
	{
        var userId = await _identityService.GetUserIdAsync();
        var models = await _recipeRepository.FilterRecipesAsync(recipeFilterParams, userId);

		foreach(var model in models)
		{
            if (model.Image == null)
            {
                model.Image = new ImageDto { Id = -1, Url = "no-image.jpg" };
            }
        }

		return models;
	}
	public async Task<IEnumerable<UnitDto>> GetUnitsWithUnitType(UnitType unitType)
    {
		var models = await _recipeRepository.GetUnitsWithUnitTypeAsync(unitType);
		return models;
	}

    
    public void AddNoteToRecipe(int recipeId, string note, string? userId = null)
    {
        _recipeRepository.AddNoteToRecipe(recipeId, note, userId);
	}
    
    public async Task<PaginatedList<IngredientDto>> GetIngredientsPagedAsync(int page, int pageSize)
    {
        return null;
        //var res = await _recipeRepository.GetIngredientsPagedAsync(page, pageSize);
        //return res;
    }
}