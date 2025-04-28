namespace MaxRecept.Application.Services.Interfaces;

public interface INoteService
{
    Task<string?> GetRecipeNoteAsync(int recipeId);
    Task AddNoteToRecipeAsync(int recipeId, string note);
}