using MaxRecept.Application.Services;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages;

public partial class Counter : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService{ get; set; }

    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
        var test = RecipeService.GetRecipeByIdAsync(-1);
    }
}
