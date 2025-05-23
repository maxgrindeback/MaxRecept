using Mapster;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Components.ViewModels;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public class IngredientDisplayInfo
{
    public int IngredientId { get; set; }
    public double DisplayQuantity { get; set; }
    public UnitDto DisplayUnit { get; set; } = default!;
}

public partial class ViewRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required ILikeService LikeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    [Parameter] public int Id { get; set; }

    public ViewRecipeViewModel? Recipe { get; set; }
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

    // Used to show ingredients in instructions
    private readonly Dictionary<int, IngredientDisplayInfo> _currentIngredientDisplayInfo = [];


    protected override async Task OnInitializedAsync()
    {
        var recipe = await RecipeService.GetRecipeByIdAsync(Id);
        Recipe = recipe.Adapt<ViewRecipeViewModel>();
        _isSignedIn = await IdentityService.IsSignedInAsync();
        _selectedServings = Recipe.Servings;

        if (_isSignedIn)
        {
            _hasLikedRecipe = await LikeService.HasLikedRecipeAsync(Id);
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
        StateHasChanged();
    }
}