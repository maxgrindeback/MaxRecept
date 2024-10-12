using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }


    [Parameter]
	public string Query { get; set; } = string.Empty;

    private bool OnlyLiked { get; set; } = false;

	private IEnumerable<RecipeViewModel> searchResults = [];

	protected override async Task OnInitializedAsync()
	{
        var uri = new Uri(NavigationManager.Uri);
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        string q = query["q"] ?? string.Empty;
        bool liked = query["onlyLiked"] != null && bool.TryParse(query["onlyLiked"], out bool result) ? result : false;

        RecipeFilterParams filters = new RecipeFilterParams
        {
            Query = q,
            OnlyLiked = liked
        };

	    searchResults = await RecipeService.FilterRecipes(filters);
	}

    private void HandleSearchInput()
    {
        NavigationManager.NavigateTo($"/Search?q={Query}&onlyLiked={OnlyLiked}", true);
    }

}
