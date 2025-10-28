using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Search : ComponentBase
{

	[Inject] public required IRecipeService RecipeService { get; set; }
	[Inject] public required IRecipeTagService RecipeTagService { get; set; }
	[Inject] public required IIngredientService IngredientService { get; set; }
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

    [Parameter, SupplyParameterFromQuery]
    public string Tags { get; set; } = string.Empty;
    
    [Parameter, SupplyParameterFromQuery]
    public string Ingredients { get; set; } = string.Empty;
    
    [Parameter, SupplyParameterFromQuery]
    public bool MatchAllIngredients { get; set; } = false;


    // Filter values for when the parameter isn't enough
    private SortByValues SelectedSortBy { get; set; }
    private SortOrderValues SelectedSortOrder { get; set; }


    private IEnumerable<AutocompleteOptionDto> _selectedIngredients = [];
    private IEnumerable<AutocompleteOptionDto> _ingredientOptions = [];
    private IEnumerable<AutocompleteOptionDto> _selectedTags = [];
    private IEnumerable<AutocompleteOptionDto> _tagOptions = [];
    private IEnumerable<RecipeSearchResultDto> searchResults = [];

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
        Tags ??= string.Empty;
        Ingredients ??= string.Empty;
        List<int> recipeTagIds = [];
        List<int> ingredientIds = [];

        _tagOptions = await RecipeTagService.RecipeTagAutocomplete(""); // temporary
        _ingredientOptions = await IngredientService.IngredientAutocomplete("");
        _ingredientOptions = _ingredientOptions
            .GroupBy(i => i.Category)
            .SelectMany(g =>
            {
                var header = new AutocompleteOptionDto("", "", g.Key) { IsGroupHeader = true };
                return new[] { header }.Concat(g);
            })
            .ToList();

        if (Tags.Length > 0)
        {
            recipeTagIds = Tags
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.TryParse(id, out var parsedId) ? parsedId : (int?)null)
                .OfType<int>()
                .ToList();
        }
        if (Ingredients.Length > 0)
        {
            ingredientIds = Ingredients
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.TryParse(id, out var parsedId) ? parsedId : (int?)null)
                .OfType<int>()
                .ToList();
        }

        // Sync filters with query parameters if they exist or set to defaults
        SelectedSortBy = Enum.TryParse<SortByValues>(SortBy, true, out var parsedSortBy) ? parsedSortBy : SortByValues.Rating;
        SelectedSortOrder = Enum.TryParse<SortOrderValues>(SortOrder, true, out var parsedSortOrder) ? parsedSortOrder : SortOrderValues.Desc;

        if (ingredientIds.Any())
        {
            var tagIdStrings = ingredientIds.Select(id => id.ToString()).ToHashSet();
            _selectedIngredients = _ingredientOptions
                .Where(opt => tagIdStrings.Contains(opt.Id))
                .ToList();
        }
        if (recipeTagIds.Any())
        {
            var tagIdStrings = recipeTagIds.Select(id => id.ToString()).ToHashSet();
            _selectedTags = _tagOptions
                .Where(opt => tagIdStrings.Contains(opt.Id))
                .ToList();
        }

        // Don't limit to only liked recipes if user is not logged in
        if (!await IdentityService.IsSignedInAsync())
        {
            OnlyLiked = false;
        }

        // Filter list based on query parameters
        RecipeFilterParamsDto filters = new()
        {
            Query = Query,
            OnlyLiked = OnlyLiked,
            SortBy = (int)(Enum.TryParse<SortByValues>(SortBy, true, out var sb) ? sb : 0),
            SortOrder = (int)(Enum.TryParse<SortOrderValues>(SortOrder, true, out var so) ? so : 0),
            RecipeTagIds = recipeTagIds,
            IngredientIds = ingredientIds,
            MatchAllIngredients = MatchAllIngredients
        };

	    searchResults = await RecipeService.FilterRecipes(filters);
	}

    private void GetRecipes()
    {
        // SortOrder And SortBy are not updated automatically
        SortBy = SelectedSortBy.ToString();
        SortOrder = SelectedSortOrder.ToString();

        // Build url with selected paramers and navigate to it
        var searchUrl = UrlBuilder.BuildSearchUrl("/Search", Query, OnlyLiked, SortBy, SortOrder, _selectedTags.Select(i => i.Id), _selectedIngredients.Select(i => i.Id), MatchAllIngredients);
        NavigationManager.NavigateTo(searchUrl, true);
    }

    private void ClearFilters()
    {
        NavigationManager.NavigateTo($"/Search", true);
    }
}
