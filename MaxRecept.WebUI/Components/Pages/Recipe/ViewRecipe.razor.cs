using MaxRecept.Application.Services;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{

    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    [Parameter] public int Id { get; set; }

    public Domain.Models.Recipe? Recipe { get; set; }

    private bool hasLikedRecipe;
    private bool mouseOverLike;
    private int selectedValue = 0;
    string? userId;

    protected override async Task OnInitializedAsync()
    {
        Recipe = await RecipeService.GetRecipeByIdAsync(Id);
        userId = await IdentityService.GetUserIdAsync();
        if (userId != null)
        {
            hasLikedRecipe = await RecipeService.HasLikedRecipe(Id, userId);
        }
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
        foreach(var ingredient in Recipe!.RecipeIngredients)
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
}