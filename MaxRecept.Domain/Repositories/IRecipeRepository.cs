using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Models;

namespace MaxRecept.Domain.Repositories;

public interface IRecipeRepository
{
    Task<Recipe?> GetRecipeById(int id);
    Task<IEnumerable<AutocompleteOption>> IngredientAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> RecipeAutocomplete(string term);
    Task<IEnumerable<AutocompleteOption>> UnitAutocomplete(string term);
}