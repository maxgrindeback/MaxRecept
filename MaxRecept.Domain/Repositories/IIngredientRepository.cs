using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IIngredientRepository
{
    Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
    Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync();
    Task<int> GetTotalIngredientCountAsync();
    Task<IEnumerable<RecipeIngredientSetDto>> GetRecipeIngredientSetsByRecipeIdAsync(int recipeId);
    Task<int> AddIngredientAsync(IngredientDto dto);
    Task<bool> DeleteIngredientAsync(int id);
    Task UpdateIngredientAsync(IngredientDto dto);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
}