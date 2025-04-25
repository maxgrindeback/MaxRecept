using Blazored.LocalStorage;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required ICommentService CommentService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required ILogger<ViewRecipe> Logger { get; set; }
    [Inject] public required ILocalStorageService LocalStorage { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }

    [Parameter] public int Id { get; set; }

    public ViewRecipeDto? Recipe { get; set; }
    public IEnumerable<CommentDto>? Comments { get; set; }

    private bool hasLikedRecipe;
    private bool mouseOverLike;
    private bool editUnitMode;
    string? userId;
    private bool _initialized = false;

    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_initialized || Recipe == null)
            return;

        _initialized = true;

        await SetDataFromLocalStorage();
    }

    private async Task RefreshData()
    {
        Recipe = await RecipeService.GetRecipeByIdAsync(Id);
        Comments = await CommentService.GetCommentsAsync(Id);
        userId = await IdentityService.GetUserIdAsync();

        if (userId != null)
        {
            hasLikedRecipe = await RecipeService.HasLikedRecipe(Id, userId);
        }
    }
    private async Task SetDataFromLocalStorage()
    {
        var localNote = await LocalStorage.GetItemAsync<string>($"recipe-note-{Id}");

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
        foreach (var ingredient in Recipe!.RecipeIngredientSets.SelectMany(set => set.RecipeIngredients))
        {
            if (ingredient.Unit!.Type != UnitType.Other && ingredient.Unit.ConversionFactor > 0)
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
    private async Task OnCommentAdded()
    {
        await RefreshData();
        await SetDataFromLocalStorage();
        StateHasChanged();
    }
    private void OnUserCardClick()
    {
        NavigationManager.NavigateTo($"/User/{Recipe!.CreatedByUserId}");
    }
}