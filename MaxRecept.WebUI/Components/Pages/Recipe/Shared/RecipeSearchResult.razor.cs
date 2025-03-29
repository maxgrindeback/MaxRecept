using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class RecipeSearchResult : ComponentBase
{
    [Parameter] public required Domain.Models.ViewRecipe Recipe { get; set; }
    private int RoundedRating => (int)Math.Round(Recipe.Rating);
}