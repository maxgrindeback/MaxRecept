using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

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


    private List<AutocompleteOptionDto> _selectedIngredients = [];
    private IEnumerable<AutocompleteOptionDto> SelectedIngredients
    {
        get => _selectedIngredients;
        set
        {
            // figure out what the user just clicked
            var incoming = value?.ToList() ?? new();

            // find the difference between the new list and the current one
            var newlySelected = incoming.Except(_selectedIngredients).ToList();
            var removed = _selectedIngredients.Except(incoming).ToList();

            if (newlySelected.Count == 1 && _selectedIngredients.Any(x => x.Id == newlySelected[0].Id))
            {
                // toggled same item: remove it
                _selectedIngredients = _selectedIngredients
                    .Where(i => i.Id != newlySelected[0].Id)
                    .ToList();
            }
            else
            {
                // default behavior (add or remove as needed)
                _selectedIngredients = incoming
                    .Where(i => !i.IsGroupHeader)
                    .DistinctBy(i => i.Id)
                    .ToList();
            }
        }
    }

    private List<AutocompleteOptionDto> _selectedTags = [];
    private IEnumerable<AutocompleteOptionDto> SelectedTags
    {
        get => _selectedTags;
        set
        {
            // figure out what the user just clicked
            var incoming = value?.ToList() ?? new();

            // find the difference between the new list and the current one
            var newlySelected = incoming.Except(_selectedTags).ToList();
            var removed = _selectedTags.Except(incoming).ToList();

            if (newlySelected.Count == 1 && _selectedTags.Any(x => x.Id == newlySelected[0].Id))
            {
                // toggled same item: remove it
                _selectedTags = _selectedTags
                    .Where(i => i.Id != newlySelected[0].Id)
                    .ToList();
            }
            else
            {
                // default behavior (add or remove as needed)
                _selectedTags = incoming
                    .Where(i => !i.IsGroupHeader)
                    .DistinctBy(i => i.Id)
                    .ToList();
            }
        }
    }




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
            SelectedIngredients = await IngredientService.GetIngredientAutocompleteOptionsFromIngredientIds(ingredientIds);
        }
        if (recipeTagIds.Any())
        {
            SelectedTags = await RecipeTagService.GetRecipeTagAutocompleteOptionsFromRecipeTagIds(recipeTagIds);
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
        var searchUrl = UrlBuilder.BuildSearchUrl("/Search", Query, OnlyLiked, SortBy, SortOrder, SelectedTags.Select(i => i.Id), SelectedIngredients.Select(i => i.Id), MatchAllIngredients);
        NavigationManager.NavigateTo(searchUrl, true);
    }

    private void ClearFilters()
    {
        NavigationManager.NavigateTo($"/Search", true);
    }

    //TODO använd inte fluentui OptionsSearchEventArgs

    private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        var items = await IngredientService.IngredientAutocomplete(e.Text);

        if (items.FirstOrDefault()?.Category != null)
        {
            // Group items by category
            items = items
                .GroupBy(item => item.Category)
                .SelectMany(group =>
                {
                    var header = new AutocompleteOptionDto("", "", group.Key) { IsGroupHeader = true };
                    var items = group.Select(item => item);
                    return new[] { header }.Concat(items);
                });
        }

        e.Items = items;
    }
    
    private async Task OnRecipeTagSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 0)
        {
            e.Items = null;
            return;
        }
        e.Items = await RecipeTagService.RecipeTagAutocomplete(e.Text);
    }
}
