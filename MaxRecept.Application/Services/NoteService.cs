using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.Repositories;

namespace MaxRecept.Application.Services;
public class NoteService(INoteRepository noteRepository, IIdentityService identityService) : INoteService
{
    private readonly INoteRepository _noteRepository = noteRepository;
    private readonly IIdentityService _identityService = identityService;

    public async Task<string?> GetRecipeNoteAsync(int recipeId)
    {
        var userId = await _identityService.GetUserIdAsync();

        if(userId != null)
        {
            return _noteRepository.GetRecipeNote(recipeId, userId);
        }
        else
        {
            return null;
        }
    }

    public async Task AddNoteToRecipeAsync(int recipeId, string note)
    {
        var userId = await _identityService.GetUserIdAsync();

        if (userId != null)
            _noteRepository.AddNoteToRecipe(recipeId, note, userId);
    }
}