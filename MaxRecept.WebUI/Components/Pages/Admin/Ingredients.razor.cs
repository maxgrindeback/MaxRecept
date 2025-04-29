using Mapster;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Ingredients : ComponentBase
{
	[Inject] public required IIngredientService IngredientService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private List<AdminIngredientViewModel>? IngredientViewModels { get; set; }
    private IEnumerable<IngredientCategoryDto>? Categories { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var ingredients = await IngredientService.GetAllIngredientsAsync();
        IngredientViewModels = ingredients.Adapt<List<AdminIngredientViewModel>>();
        Categories = await IngredientService.GetAllIngredientCategoriesAsync();
    }

    private async Task SaveIngredient(AdminIngredientViewModel ingredient)
    {
        try
        {
            if(ingredient.Id > 0)
            {
                await IngredientService.UpdateIngredientAsync(ingredient.Adapt<IngredientDto>());
            }
            else
            {
                await IngredientService.AddIngredientAsync(ingredient.Adapt<IngredientDto>());
            }
            ingredient.HasUnsavedChanges = false;
            ToastService.ShowToast(
                ToastIntent.Success,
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

    private void AddIngredient()
    {
        if (IngredientViewModels == null)
            return;

        AdminIngredientViewModel ingredient = new()
        {
            Id = 0,
            IngredientCategoryId = 1,
            HasUnsavedChanges = true
        };

        IngredientViewModels.Insert(0, ingredient);
    }

    private static void SetUnsavedChanges(AdminIngredientViewModel ingredient)
    {
        ingredient.HasUnsavedChanges = true;
    }
}
