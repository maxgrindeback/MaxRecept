using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }


    [Parameter, SupplyParameterFromQuery(Name = "q")]
    public string Query { get; set; } = string.Empty;

    [Parameter, SupplyParameterFromQuery]
    public bool OnlyLiked { get; set; } = false;

    [Parameter, SupplyParameterFromQuery]
    public string SortBy { get; set; } = string.Empty;
    
    [Parameter, SupplyParameterFromQuery]
    public string SortOrder { get; set; } = string.Empty;


    private IEnumerable<Domain.Models.Recipe> searchResults = [];
    private SortByValues SelectedSortBy { get; set; } = SortByValues.Rating;
    private SortOrderValues SelectedSortOrder { get; set; } = SortOrderValues.Desc;


    private readonly Dictionary<SortByValues, string> sortByOptions = new()
    {
        { SortByValues.Name, "Namn" },
        { SortByValues.Rating, "Betyg" },
        { SortByValues.DateCreated, "Datum skapad" },
        { SortByValues.DateModified, "Senast ändrad" }
    };

    private readonly Dictionary<SortOrderValues, string> sortOrderOptions = new()
    {
        { SortOrderValues.Asc, "Stigande" },
        { SortOrderValues.Desc, "Fallande" }
    };

    protected override async Task OnInitializedAsync()
	{
        RecipeFilterParams filters = new()
        {
            Query = Query,
            OnlyLiked = OnlyLiked,
            SortBy = (int)(Enum.TryParse<SortByValues>(SortBy, true, out var sb) ? sb : 0),
            SortOrder = (int)(Enum.TryParse<SortOrderValues>(SortOrder, true, out var so) ? so : 0)
        };

	    searchResults = await RecipeService.FilterRecipes(filters);
	}

    private void GetRecipes()
    {
        // SortOrder And SortBy are not updated automatically
        SortBy = SelectedSortBy.ToString();
        SortOrder = SelectedSortOrder.ToString();

        //TODO BuildSearchUrl should not add default values to url

        // Build url with selected paramers and navigate to it
        var searchUrl = UrlBuilder.BuildSearchUrl("/Search", Query, OnlyLiked, SortBy, SortOrder);
        NavigationManager.NavigateTo(searchUrl, true);
    }

}
