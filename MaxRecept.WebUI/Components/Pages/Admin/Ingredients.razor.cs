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
    [Inject] public required IDialogService DialogService { get; set; }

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
                ingredient.Id = await IngredientService.AddIngredientAsync(ingredient.Adapt<IngredientDto>());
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
    
    private async Task DeleteIngredient(AdminIngredientViewModel ingredient)
    {
        var dialog = await DialogService.ShowConfirmationAsync("Är du säker på att du vill ta bort raden? <br />Om den används i ett recept kommer det att misslyckas.", "Ja", "Nej", "Ta bort rad?");

        if ((await dialog.Result).Cancelled)
        {
            return;
        }

        try
        {
            if (ingredient.Id > 0)
            {
                var deleted = await IngredientService.DeleteIngredientAsync(ingredient.Id);
                if (deleted)
                {
                    ToastService.ShowToast(
                        ToastIntent.Success,
                        "Borttagen",
                        3000
                    );
                    IngredientViewModels!.Remove(ingredient);
                }
                else
                {
                    ToastService.ShowToast(
                        ToastIntent.Error,
                        "Kunde inte ta bort",
                        3000
                    );
                }
            }
        }
        catch (Exception ex)
        {
            ToastService.ShowToast(
                ToastIntent.Error,
                "Något gick fel",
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
