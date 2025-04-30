using MaxRecept.Domain.DTOs;

namespace MaxRecept.WebUI.Components.ViewModels;

public class AdminRecipeTagViewModel : RecipeTagDto
{
    public bool HasUnsavedChanges { get; set; } = false;
}
