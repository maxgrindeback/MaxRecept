using Blazored.LocalStorage;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;
public partial class Rating : ComponentBase
{
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IRatingService RatingService { get; set; }
    [Inject] public required ILogger<ViewRecipe> Logger { get; set; }
    [Inject] public required ILocalStorageService LocalStorage { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }

    [Parameter] public required int RecipeId { get; set; }

    public RecipeRatingDto? RecipeRating { get; set; }

    protected string? userId;
    private bool _initialized = false;
    private object ratingKey = new();
    private int RatingValueDisplay { get; set; }
    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_initialized || RecipeRating == null)
            return;

        _initialized = true;

        RatingValueDisplay = (int)Math.Round(RecipeRating!.Rating);

        await SetDataFromLocalStorage();
    }

    private async Task RefreshData()
    {
        RecipeRating = await RatingService.GetRecipeRating(RecipeId);
        RatingValueDisplay = (int)Math.Round(RecipeRating!.Rating);
        userId = await IdentityService.GetUserIdAsync();
    }

    private async Task OnStarClick()
    {
        var selected = RatingValueDisplay;

        // Reset rating to original value after click
        RatingValueDisplay = (int)Math.Round(RecipeRating!.Rating);
        ratingKey = new object(); // Makes the rating component reset visually

        await OpenRateDialogAsync(selected);
    }

    private async Task OpenRateDialogAsync(int? preselected = null)
    {
        var context = new RateRecipeDialogContext
        {
            UserRating = preselected ?? RecipeRating?.UserRating ?? 0,
            RecipeId = RecipeId,
            UserId = userId
        };

        var parameters = new DialogParameters<RateRecipeDialog>
        {
            { x => x.Content, context }
        };

        var dialog = await DialogService.ShowAsync<RateRecipeDialog>(
            "Betygsätt receptet",
            parameters,
            new DialogOptions
            {
                CloseOnEscapeKey = true,
                MaxWidth = MaxWidth.ExtraSmall
            }
        );

        var result = await dialog.Result;
        if (result == null || result.Canceled) return;

        if (result.Data is RateRecipeDialogContext data)
        {
            try
            {
                if(data.UserRating < 1 || data.UserRating > 5)
                {
                    Snackbar.Add("Betyget måste vara mellan 1-5", Severity.Error);
                    return;
                }

                RatingService.RateRecipe(RecipeId, data.UserRating, userId, RecipeRating?.UserRating);
                await RefreshData();

                if (userId == null)
                    await LocalStorage.SetItemAsync($"recipe-rating-{RecipeId}", data.UserRating);

                await SetDataFromLocalStorage();
                Snackbar.Add("Tack för ditt betyg!", Severity.Success);
            }
            catch (Exception ex) {
                Snackbar.Add("Något gick fel", Severity.Error);
                Logger.LogError(ex, "Failed to rate recipe {RecipeId} by user {UserId}", RecipeId, userId);
            }
        }
    }

    private async Task SetDataFromLocalStorage()
    {
        if (RecipeRating == null) return;

        var localRating = await LocalStorage.GetItemAsync<string>($"recipe-rating-{RecipeId}");

        if (!string.IsNullOrEmpty(localRating))
        {
            if (userId == null)
            {
                RecipeRating.UserRating = int.Parse(localRating);
            }
            else
            {
                // TODO: visa inte varje gång metoden anropas, och kanske visa längre (eller så får man kryssa själv) om det är svårt att hinna läsa
                Snackbar.Add("Detta recept har betygsatts av någon på denna enhet som inte var inloggad. Logga ut om du vill se det betyget.", Severity.Warning);
            }
        }

        StateHasChanged();
    }
}
