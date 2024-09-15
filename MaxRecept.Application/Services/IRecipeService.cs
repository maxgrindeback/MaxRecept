using MaxRecept.Application.ViewModels;

namespace MaxRecept.Application.Services;

public interface IRecipeService
{
    Task<RecipeViewModel> GetRecipeByIdAsync(int id);
}