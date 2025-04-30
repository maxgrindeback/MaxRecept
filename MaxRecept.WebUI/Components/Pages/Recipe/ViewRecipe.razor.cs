using Mapster;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Components.ViewModels;
using MaxRecept.WebUI.Utilities;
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

    public ViewRecipeViewModel? Recipe { get; set; }
    private bool _hasLikedRecipe;
    private bool _mouseOverLike;
    private bool _editUnitMode;
    private bool _isSignedIn;

    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    private async Task RefreshData()
    {
        var recipe = await RecipeService.GetRecipeByIdAsync(Id);
        Recipe = recipe.Adapt<ViewRecipeViewModel>();
        _isSignedIn = await IdentityService.IsSignedInAsync();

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
}