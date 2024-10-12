using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class RecipeSearchResult : ComponentBase
{
    [Parameter] public required RecipeViewModel Recipe { get; set; }
}