using Mapster;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Pages.Recipe.Shared;
using MaxRecept.WebUI.Components.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required ILikeService LikeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    [Parameter] public int Id { get; set; }

    public RecipeDto? Recipe { get; set; }
    private bool _hasLikedRecipe;
    private bool _mouseOverLike;
    private bool _editUnitMode;
    private bool _isSignedIn;
    private int _selectedServings;
    public string SelectedServings
    {
        get => _selectedServings.ToString();
        set
        {
            if (int.TryParse(value, out var result))
            {
                _selectedServings = result;
            }
        }
    }
    public string ActiveMinutesFormatted => FormatTime(Recipe?.ActiveMinutes ?? 0);
    public string TotalMinutesFormatted => FormatTime(Recipe?.TotalMinutes ?? 0);


    private readonly Dictionary<int, IngredientDisplayInfo> _currentIngredientDisplayInfo = [];

    protected override async Task OnInitializedAsync()
    {
        Recipe = await RecipeService.GetRecipeByIdAsync(Id);
        _isSignedIn = await IdentityService.IsSignedInAsync();
        _selectedServings = Recipe.Servings;

        if (_isSignedIn)
        {
            _hasLikedRecipe = await LikeService.HasLikedRecipeAsync(Id);
        }

        // Saving quantities & units for displaying in instructions
        foreach (var ingr in Recipe.RecipeIngredientSets.SelectMany(s => s.RecipeIngredients))
        {
            _currentIngredientDisplayInfo[ingr.Id] = new IngredientDisplayInfo
            {
                IngredientId = ingr.Id,
                DisplayQuantity = ingr.Quantity,
                DisplayUnit = ingr.Unit!
            };
        }
    }

    private void OnMouseOverLike()
    {
        _mouseOverLike = true;
    }

    private void OnMouseLeavingLike()
    {
        _mouseOverLike = false;
    }
    private void ToggleLike()
    {
        if (_isSignedIn)
        {
            if (_hasLikedRecipe)
            {
                LikeService.RemoveLikeFromRecipeAsync(Id);
                _hasLikedRecipe = false;
            }
            else
            {
                LikeService.LikeRecipeAsync(Id);
                _hasLikedRecipe = true;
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

    private void HandleIngredientDisplayInfoChanged(IngredientDisplayInfo info)
    {
        _currentIngredientDisplayInfo[info.IngredientId] = info;
    }

    // TODO flytta
    private static string FormatTime(int minutes)
    {
        if (minutes < 60)
            return $"{minutes} minuter";

        int hours = minutes / 60;
        int remainingMinutes = minutes % 60;

        string hourPart = hours == 1 ? "1 timme" : $"{hours} timmar";

        return remainingMinutes == 0
            ? hourPart
            : $"{hourPart} {remainingMinutes} minuter";
    }
}