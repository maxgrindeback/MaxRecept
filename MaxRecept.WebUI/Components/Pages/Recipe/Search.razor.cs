using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }


    [Parameter, SupplyParameterFromQuery(Name = "q")]
    public string Query { get; set; } = string.Empty;

    [Parameter, SupplyParameterFromQuery]
    public bool OnlyLiked { get; set; } = false;

	private IEnumerable<RecipeViewModel> searchResults = [];

	protected override async Task OnInitializedAsync()
	{
        RecipeFilterParams filters = new RecipeFilterParams
        {
            Query = Query,
            OnlyLiked = OnlyLiked
        };

	    searchResults = await RecipeService.FilterRecipes(filters);
	}

    private void GetRecipes()
    {
        var searchUrl = UrlBuilder.BuildSearchUrl("/Search", Query, OnlyLiked);
        NavigationManager.NavigateTo(searchUrl, true);
    }

}
