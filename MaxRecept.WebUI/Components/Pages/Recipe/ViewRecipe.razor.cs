using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Pages.Recipe.Shared;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required ILikeService LikeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }

    [Parameter] public int Id { get; set; }

    public RecipeDto? Recipe { get; set; }
    private bool _hasLikedRecipe;
    private bool _mouseOverLike;
    private bool _editUnitMode;
    private bool _isSignedIn;
    private int _selectedServings;
    private int _currentIndex = 0;

    // Default to empty to prevent transition animation on page load
    private string _enterClass = "";
    private string _exitClass = "";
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

    private void OnSlideChanged(int newIndex)
    {
        // forward
        if (newIndex > _currentIndex)
        {
            _enterClass = "slideIn-right";
            _exitClass = "slideOut-left";
        }
        // backward
        else if (newIndex < _currentIndex)
        {
            _enterClass = "slideIn-left";
            _exitClass = "slideOut-right";
        }

        _currentIndex = newIndex;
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
            Snackbar.Add("Du måste vara inloggad för att kunna gilla ett recept", Severity.Info);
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