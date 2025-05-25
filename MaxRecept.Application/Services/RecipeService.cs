using FluentValidation;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class RecipeService(IRecipeRepository recipeRepository,
    IIngredientRepository ingredientRepository,
    IInstructionRepository instructionRepository,
    IIdentityService identityService,
    IValidator<RecipeDto> validator) : IRecipeService
{
    private readonly IRecipeRepository _recipeRepository = recipeRepository;
    private readonly IIngredientRepository _ingredientRepository = ingredientRepository;
    private readonly IInstructionRepository _instructionRepository = instructionRepository;
    private readonly IIdentityService _identityService = identityService;
    private readonly IValidator<RecipeDto> _validator = validator;
    public async Task<RecipeDto> GetRecipeByIdAsync(int id)
    {
        var userId = await _identityService.GetUserIdAsync();
        var dto = await _recipeRepository.GetRecipeByIdAsync(id, userId);

        //if (dto == null) kommer inte ihåg varför jag kommenterade bort det
        //{
        //	throw new NotFoundException($"Recipe with ID {id} not found.");
        //}

        dto.RecipeIngredientSets = (await _ingredientRepository.GetRecipeIngredientSetsByRecipeIdAsync(id)).ToList();
        dto.Instructions = (await _instructionRepository.GetInstructionsByRecipeIdAsync(id)).ToList();

        // Placeholder image if no image has been uploaded. Kanske ska skötas av blazor istället
        if (!dto.Images.Any())
		{
			dto.Images.Add(new ImageDto { Id = -1, Url = "no-image.jpg" });
		}

		return dto;
    }

    public async Task<RecipeDto> GetEditRecipeByIdAsync(int id)
    {
        return await _recipeRepository.GetEditRecipeByIdAsync(id);
    }

    public async Task UpdateRecipeAsync(RecipeDto dto)
    {
        var userId = await _identityService.GetUserIdAsync();
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        var result = await _validator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }

        // Filter out duplicate tags
        dto.RecipeTags = dto.RecipeTags
            .DistinctBy(t => t.Id)
            .ToList();

        dto.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.SaveRecipeAsync(dto, userId);
    }
	
	public async Task AddRecipeAsync(RecipeDto dto)
    {
        var userId = await _identityService.GetUserIdAsync();
        if (string.IsNullOrEmpty(userId))
        {
            return;
        }

        var result = await _validator.ValidateAsync(dto);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }

        // Filter out duplicate tags
        dto.RecipeTags = dto.RecipeTags
            .DistinctBy(t => t.Id)
            .ToList();

        dto.CreatedDateUtc = DateTime.UtcNow;
        dto.ModifiedDateUtc = DateTime.UtcNow;
        await _recipeRepository.SaveRecipeAsync(dto, userId);
    }

    public async Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term)
    {
        return await _recipeRepository.RecipeAutocompleteAsync(term);
    }

	public async Task<IEnumerable<RecipeSearchResultDto>> FilterRecipes(RecipeFilterParamsDto recipeFilterParams)
	{
        var userId = await _identityService.GetUserIdAsync();
        var dtos = await _recipeRepository.FilterRecipesAsync(recipeFilterParams, userId);

		foreach(var dto in dtos)
		{
            if (dto.Image == null)
            {
                dto.Image = new ImageDto { Id = -1, Url = "no-image.jpg" };
            }
        }

		return dtos;
	}
}