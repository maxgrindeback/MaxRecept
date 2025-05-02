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
        return await _recipeRepository.GetEditRecipeByIdAsync(id);
    }

    public async Task UpdateRecipeAsync(EditRecipeDto model)
    {
        model.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.SaveRecipeAsync(model);
    }
	
	public async Task AddRecipeAsync(EditRecipeDto model)
    {
        model.CreatedDateUtc = DateTime.UtcNow;
        model.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.SaveRecipeAsync(model);
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term)
    {
        return await _recipeRepository.RecipeAutocompleteAsync(term);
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
}