using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public class RateRecipeDialogBase : ComponentBase
{
    [CascadingParameter] protected IMudDialogInstance MudDialog { get; set; } = default!;

    [Parameter] public RateRecipeDialogContext Content { get; set; } = new();

    protected void Cancel() => MudDialog.Cancel();

    protected void Save() => MudDialog.Close(DialogResult.Ok(Content));
}

public class RateRecipeDialogContext
{
    public int UserRating { get; set; }
    public int RecipeId { get; set; }
    public string? UserId { get; set; }
}