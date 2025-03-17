using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class RateRecipeDialog : ComponentBase
{
    [Parameter]
    public RateRecipeDialogContext Content { get; set; } = default!;
}

public class RateRecipeDialogContext
{
    public int UserRating { get; set; }
    public int RecipeId { get; set; }
    public string? UserId { get; set; }
}