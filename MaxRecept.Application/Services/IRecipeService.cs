using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;

namespace MaxRecept.Application.Services;

public interface IRecipeService
{
    Task<RecipeViewModel> GetRecipeByIdAsync(int id);
    Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term);
}