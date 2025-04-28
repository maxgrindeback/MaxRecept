using MaxRecept.Application.Common;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;

namespace MaxRecept.Application.Services.Interfaces;

public interface IRecipeService
{
    Task<ViewRecipeDto> GetRecipeByIdAsync(int id);
    Task<EditRecipeDto> GetEditRecipeByIdAsync(int id);
    Task UpdateRecipeAsync(EditRecipeDto model);
    Task AddRecipeAsync(EditRecipeDto model);
	Task<UnitDto?> GetUnitByIdAsync(int id);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
	Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocomplete(string term);
	Task<IEnumerable<AutocompleteOptionDto>> RecipeTagAutocomplete(string term);
    Task<IEnumerable<AutocompleteOptionDto>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOptionDto>> UnitAutocomplete(string term);
	Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
	Task<IEnumerable<AutocompleteOptionDto>> GetRecipeTagAutocompleteOptionsFromRecipeTagIds(IEnumerable<int> recipeTagIds);
	Task<IEnumerable<RecipeSearchResultDto>> FilterRecipes(RecipeFilterParamsDto recipeFilterParams);
	Task<IEnumerable<UnitDto>> GetUnitsWithUnitType(UnitType unitType);
}