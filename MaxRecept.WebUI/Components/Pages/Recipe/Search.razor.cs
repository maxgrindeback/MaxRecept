using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.Infrastructure.Services;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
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
    private SortByValues SelectedSortBy { get; set; }
    private SortOrderValues SelectedSortOrder { get; set; }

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

        // Sync selected sorting enums with query parameters or fallback to defaults (Rating/Desc)
        SelectedSortBy = Enum.TryParse<SortByValues>(SortBy, true, out var parsedSortBy) ? parsedSortBy : SortByValues.Rating;
        SelectedSortOrder = Enum.TryParse<SortOrderValues>(SortOrder, true, out var parsedSortOrder) ? parsedSortOrder : SortOrderValues.Desc;

        // Don't limit to only liked recipes if user is not logged in
        if (!await IdentityService.IsSignedInAsync())
        {
            OnlyLiked = false;
        }

        // Filter list based on query parameters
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

        // Build url with selected paramers and navigate to it
        var searchUrl = UrlBuilder.BuildSearchUrl("/Search", Query, OnlyLiked, SortBy, SortOrder);
        NavigationManager.NavigateTo(searchUrl, true);
    }

}
