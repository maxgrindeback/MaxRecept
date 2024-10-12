using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }


    [Parameter]
	public string Query { get; set; } = string.Empty;

	private IEnumerable<RecipeViewModel> searchResults = [];

	protected override async Task OnInitializedAsync()
	{
		if (Query.Length > 0)
		{
			searchResults = await RecipeService.SearchRecipes(Query);
		}
	}

    private void HandleSearchInput()
    {
        if (Query.Length > 0)
        {
            NavigationManager.NavigateTo($"/Search/{Query}");
        }
    }

}
