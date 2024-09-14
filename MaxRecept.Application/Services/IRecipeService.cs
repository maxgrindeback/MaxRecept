namespace MaxRecept.Application.Services;

public interface IRecipeService
{
    Task<Recipe> GetRecipeByIdAsync(int id);
}
