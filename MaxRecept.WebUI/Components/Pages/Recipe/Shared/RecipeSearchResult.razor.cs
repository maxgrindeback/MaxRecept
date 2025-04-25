using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class RecipeSearchResult : ComponentBase
{
    [Parameter] public required Domain.DTOs.RecipeSearchResultDto Recipe { get; set; }
}