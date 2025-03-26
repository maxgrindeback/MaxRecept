using MaxRecept.Application.Services;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using System.Threading.Tasks;
using Serilog;
using Blazored.LocalStorage;
using MaxRecept.WebUI.Components.Pages.Recipe.Shared;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{

    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required ILogger<ViewRecipe> Logger { get; set; }
    [Inject] public required ILocalStorageService LocalStorage { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }

    [Parameter] public int Id { get; set; }

    public Domain.Models.Recipe? Recipe { get; set; }

    private bool hasLikedRecipe;
    private bool mouseOverLike;
    private int recipeRatingRounded;
    private bool editUnitMode;
    string? userId;
    private bool _initialized = false;

    protected override async Task OnInitializedAsync()
    {
        Recipe = await RecipeService.GetRecipeByIdAsync(Id);
        userId = await IdentityService.GetUserIdAsync();

        if (userId != null)
        {
            hasLikedRecipe = await RecipeService.HasLikedRecipe(Id, userId);
        }
        recipeRatingRounded = (int)Math.Round(Recipe.Rating);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_initialized || Recipe == null)
            return;

        _initialized = true;

        await SetDataFromLocalStorage();
    }

    private async Task SetDataFromLocalStorage()
    {
        var localNote = await LocalStorage.GetItemAsync<string>($"recipe-note-{Id}");

        var localRating = await LocalStorage.GetItemAsync<string>($"recipe-rating-{Id}");

        if (!string.IsNullOrEmpty(localRating))
        {
            if (userId == null)
            {
                Recipe!.UserRating = int.Parse(localRating);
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

        if (!string.IsNullOrEmpty(localNote))
        {
            if (!string.IsNullOrEmpty(Recipe!.RecipeNote))
            {
                Recipe.RecipeNote += $"\n{localNote}";
            }
            else
            {
                Recipe.RecipeNote = localNote;
            }

            if (userId != null)
            {
                RecipeService.AddNoteToRecipe(Id, Recipe.RecipeNote, userId);
                await LocalStorage.RemoveItemAsync($"recipe-note-{Id}");
            }

        }
        StateHasChanged();
    }

    private void OnMouseOverLike()
    {
        mouseOverLike = true;
    }

    private void OnMouseLeavingLike()
    {
        mouseOverLike = false;
    }
    private void ToggleLike()
    {
        if (userId != null)
        {
            if (hasLikedRecipe)
            {
                RecipeService.RemoveLikeFromRecipe(Id, userId);
                hasLikedRecipe = false;
            }
            else
            {
                RecipeService.LikeRecipe(Id, userId);
                hasLikedRecipe = true;
            }
        }
        else
        {
            ToastService.ShowToast(
                ToastIntent.Info,
                "Du måste vara inloggad för att kunna gilla ett recept",
                4000
            );
        }
    }

	private void UpdateServings(string selectedValue)
	{
		Recipe!.SelectedServings = selectedValue;
        UpdateQuantities();
	}

	private void UpdateQuantities()
    {
        foreach(var ingredient in Recipe!.RecipeIngredientSets.SelectMany(set => set.RecipeIngredients))
        {
            if(ingredient.Unit!.Type != UnitType.Other && ingredient.Unit.ConversionFactor > 0)
            {
			    ingredient.SelectedQuantity = (UnitConvert.ConvertBetweenUnits(ingredient.Quantity, ingredient.Unit!, ingredient.SelectedUnit!) / Recipe.Servings) * double.Parse(Recipe.SelectedServings);
            }
            else
            {
			    ingredient.SelectedQuantity = (ingredient.Quantity / Recipe.Servings) * double.Parse(Recipe.SelectedServings);
            }
        }
        StateHasChanged();
	}

    private async Task OpenRateDialogAsync()
    {
        if(Recipe == null)
        {
            return;
        }

        var context = new RateRecipeDialogContext
        {
            UserRating = Recipe.UserRating,
            RecipeId = Id,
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
            RecipeService.RateRecipe(Id, data.UserRating, userId, Recipe?.UserRating);
            Recipe = await RecipeService.GetRecipeByIdAsync(Id);
            recipeRatingRounded = (int)Math.Round(Recipe.Rating);

            var toastText = "Tack för ditt betyg!";
            var toastLength = 3000;
            var toastIntent = ToastIntent.Info;

            if (userId == null)
            {
                await LocalStorage.SetItemAsync($"recipe-rating-{Id}", data.UserRating);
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
            Logger.LogError(ex, "Failed to rate recipe {RecipeId} by user {UserId}", Id, userId);
        }
    }

    private async void SaveNote(ChangeEventArgs e)
    {
        var note = e.Value?.ToString() ?? "";

        if (userId == null)
        {
            ToastService.ShowToast(
                ToastIntent.Warning,
                "Anteckning sparad i webbläsaren. Logga in för att säkerställa att dina anteckningar inte försvinner.",
                7000
            );
            await LocalStorage.SetItemAsync($"recipe-note-{Id}", note);
            return;
        }

        try
        {
            Recipe!.RecipeNote = note;
            RecipeService.AddNoteToRecipe(Id, note, userId);
            ToastService.ShowToast(
                ToastIntent.Success,
                "Anteckning sparad!",
                2000
            );
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to save note for recipe {RecipeId} by user {UserId}", Id, userId);
            ToastService.ShowToast(
                ToastIntent.Error,
                "Kunde inte spara anteckningen.",
                4000
            );
        }
    }
    private RenderFragment RenderComments(List<Domain.Models.Comment> comments, int indentLevel) => __builder =>
    {
        foreach (var comment in comments)
        {
            if(comment.IsDeleted && !comment.Replies.Any())
            {
                continue;
            }
            var margin = indentLevel * 40;

            __builder.OpenElement(0, "div");
            __builder.AddAttribute(1, "style", $"margin-left: {margin}px; margin-top: 10px; padding: 10px; border: 1px solid gray; background-color: #f8f8f8;");

            __builder.OpenElement(2, "p");
            __builder.AddContent(3, comment.IsDeleted ? "borttagen" : comment.DisplayName ?? "Anonym");
            __builder.CloseElement();

            __builder.OpenElement(4, "p");
            __builder.AddContent(5, comment.IsDeleted ? "borttagen" : comment.Text);
            __builder.CloseElement();

            __builder.OpenElement(6, "p");
            __builder.AddContent(7, comment.CreatedAtUtc);
            __builder.CloseElement();

            __builder.CloseElement();

            if (comment.Replies.Any())
            {
                __builder.AddContent(8, RenderComments(comment.Replies, indentLevel + 1));
            }
        }
    };
}