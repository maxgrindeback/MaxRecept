using MaxRecept.Application.Services;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using System.Threading.Tasks;
using Serilog;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class ViewRecipe : ComponentBase
{

    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required ILogger<ViewRecipe> Logger { get; set; }

    [Parameter] public int Id { get; set; }

    public Domain.Models.Recipe? Recipe { get; set; }

    private bool hasLikedRecipe;
    private bool mouseOverLike;
    private int recipeRatingRounded;
    private bool editUnitMode;
    string? userId;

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

    private void RateRecipe(int value)
    {
        try
        {
            RecipeService.RateRecipe(Id, value, userId);
        }
        catch (ArgumentException ex)
        {
            //errorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            //errorMessage = "An error occurred while submitting your rating.";
            Logger.LogError(ex, "Failed to rate recipe {RecipeId} by user {UserId}", Id, userId);
        }
    }

    private void SaveNote(ChangeEventArgs e)
    {
        var note = e.Value?.ToString() ?? "";

        if (userId == null)
        {
            ToastService.ShowToast(
                ToastIntent.Info,
                "Logga in för att spara anteckningar permanent.",
                4000
            );
            return;
        }

        try
        {
            Recipe.RecipeNote = note;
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

}