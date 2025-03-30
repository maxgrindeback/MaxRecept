using Blazored.LocalStorage;
using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;
public partial class Rating : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required ILogger<ViewRecipe> Logger { get; set; }
    [Inject] public required ILocalStorageService LocalStorage { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }

    [Parameter] public required int RecipeId { get; set; }

    public RecipeRating? RecipeRating { get; set; }

    protected string? userId;
    private bool _initialized = false;
    private string cardStyle = "height:fit-content; margin-bottom: 10px; cursor: pointer; transition: transform 0.2s, box-shadow 0.2s;";
    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_initialized || RecipeRating == null)
            return;

        _initialized = true;

        await SetDataFromLocalStorage();
    }

    private async Task RefreshData()
    {
        RecipeRating = await RecipeService.GetRecipeRating(RecipeId);
        userId = await IdentityService.GetUserIdAsync();
    }

    private void OnMouseOver()
    {
        cardStyle = "height:fit-content; margin-bottom: 10px; cursor: pointer; transform: scale(1.02); box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); transition: transform 0.2s, box-shadow 0.2s;";
        StateHasChanged();
    }

    private void OnMouseOut()
    {
        cardStyle = "height:fit-content; margin-bottom: 10px; cursor: pointer; transition: transform 0.2s, box-shadow 0.2s;";
        StateHasChanged();
    }

    private async Task OpenRateDialogAsync()
    {
        var context = new RateRecipeDialogContext
        {
            UserRating = RecipeRating?.UserRating ?? 0,
            RecipeId = RecipeId,
            UserId = userId
        };

        var parameters = new DialogParameters
        {
            Title = "Betygsätt receptet",
            OnDialogResult = DialogService.CreateDialogCallback(this, HandleDialog),
            PrimaryAction = "Spara",
            PrimaryActionEnabled = /*context.UserRating > 0*/true,
            SecondaryAction = "Avbryt",
            Width = "400px",
            Height = "400px",
            TrapFocus = true,
            Modal = true
        };

        await DialogService.ShowDialogAsync<RateRecipeDialog>(
            context,
            parameters);
    }
    private async Task HandleDialog(DialogResult result)
    {
        if (result.Cancelled)
        {
            return;
        }

        try
        {
            if (result.Data is not RateRecipeDialogContext data)
            {
                return;
            }
            RecipeService.RateRecipe(RecipeId, data.UserRating, userId, RecipeRating?.UserRating);
            await RefreshData();

            var toastText = "Tack för ditt betyg!";
            var toastLength = 3000;
            var toastIntent = ToastIntent.Info;

            if (userId == null)
            {
                await LocalStorage.SetItemAsync($"recipe-rating-{RecipeId}", data.UserRating);
                toastText = "Tack för ditt betyg! Det sparas i webbläsaren så att du inte glömmer det, men logga gärna in för att säkerställa att det inte försvinner.";
                toastLength = 10000;
                toastIntent = ToastIntent.Warning;
            }
            await SetDataFromLocalStorage();

            ToastService.ShowToast(
                toastIntent,
                toastText,
                toastLength
            );
        }
        catch (ArgumentException)
        {
            //errorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            //errorMessage = "An error occurred while submitting your rating.";
            Logger.LogError(ex, "Failed to rate recipe {RecipeId} by user {UserId}", RecipeId, userId);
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
                // TODO: visa inte varje gång metoden anropas
                ToastService.ShowToast(
                    ToastIntent.Warning,
                    "Detta recept har betygsatts av någon på denna enhet som inte var inloggad. Logga ut om du vill se det betyget.",
                    7000
                );
            }
        }

        StateHasChanged();
    }
}
