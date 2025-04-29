using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Ingredients : ComponentBase
{
	[Inject] public required IIngredientService IngredientService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private IQueryable<IngredientDto>? RecipeIngredients { get; set; }
    private IEnumerable<IngredientCategoryDto>? Categories { get; set; }

    protected override async Task OnInitializedAsync()
    {
        RecipeIngredients = (await IngredientService.GetAllIngredientsAsync()).AsQueryable();
        Categories = await IngredientService.GetAllIngredientCategoriesAsync();
    }

    private async Task SaveIngredient(IngredientDto ingredient)
    {
        try
        {
            await IngredientService.UpdateIngredientAsync(ingredient);
            ingredient.HasUnsavedChanges = false;
            ToastService.ShowToast(
                ToastIntent.Info,
                "Sparat",
                3000
            );
        }
        catch (Exception ex)
        {
            ToastService.ShowToast(
                ToastIntent.Error,
                "Kunde inte spara",
                3000
            );
        }
    }

    private static void SetUnsavedChanges(IngredientDto ingredient)
    {
        ingredient.HasUnsavedChanges = true;
    }
}
