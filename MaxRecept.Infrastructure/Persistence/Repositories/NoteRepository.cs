using Mapster;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Repositories;
using MaxRecept.Infrastructure.Persistence.Entities.Recipe;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MaxRecept.Infrastructure.Persistence.Repositories;

public class NoteRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : INoteRepository
{
    public string? GetRecipeNote(int recipeId, string userId)
    {
		using var context = contextFactory.CreateDbContext();

        return context.RecipeNotes
            .Where(t => t.RecipeId == recipeId)
            .Where(t => t.UserId == userId)
            .Select(t => t.Note)
            .FirstOrDefault();
    }

	public void AddNoteToRecipe(int recipeId, string note, string? userId = null)
    {
        if (userId == null)
        {
            throw new ArgumentException("UserId is required to add a note.");
        }

        using var context = contextFactory.CreateDbContext();

        // Look for an existing note from this user for this recipe
        var existingNote = context.RecipeNotes
            .FirstOrDefault(rn => rn.RecipeId == recipeId && rn.UserId == userId);

        if (existingNote != null)
        {
            existingNote.Note = note;

			if(note == "")
			{
				context.RecipeNotes.Remove(existingNote);
			}
        }
        else
        {
            var newNote = new RecipeNote
            {
                RecipeId = recipeId,
                UserId = userId,
                Note = note
            };

            context.RecipeNotes.Add(newNote);
        }

        context.SaveChanges();
    }
}