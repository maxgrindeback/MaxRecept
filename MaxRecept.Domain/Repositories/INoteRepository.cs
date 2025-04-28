namespace MaxRecept.Domain.Repositories;

public interface INoteRepository
{
    string? GetRecipeNote(int recipeId, string userId);
    void AddNoteToRecipe(int recipeId, string note, string userId);
}