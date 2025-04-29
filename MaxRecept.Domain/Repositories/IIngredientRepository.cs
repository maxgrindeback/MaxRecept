using MaxRecept.Domain.DTOs;

namespace MaxRecept.Domain.Repositories;

public interface IIngredientRepository
{
    Task<IEnumerable<IngredientDto>> GetIngredientsPagedAsync(int skip, int take);
    Task<IEnumerable<IngredientDto>> GetAllIngredientsAsync();
    Task<IEnumerable<IngredientCategoryDto>> GetAllIngredientCategoriesAsync();
    Task<int> GetTotalIngredientCountAsync();
    Task<IEnumerable<RecipeIngredientSetDto>> GetRecipeIngredientSetsByRecipeIdAsync(int recipeId);
    Task AddIngredientAsync(IngredientDto dto);
    Task UpdateIngredientAsync(IngredientDto dto);
    Task<IngredientDto?> GetIngredientByIdAsync(int id);
    Task<IEnumerable<AutocompleteOptionDto>> IngredientAutocompleteAsync(string term);
    Task<IEnumerable<AutocompleteOptionDto>> GetIngredientAutocompleteOptionsFromIngredientIds(IEnumerable<int> ingredientIds);
}