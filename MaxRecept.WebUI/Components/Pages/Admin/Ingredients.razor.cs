using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Ingredients : ComponentBase
{
	[Inject] public required IIngredientService IngredientService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }

    private List<IngredientDto>? IngredientDtos { get; set; }
    private IEnumerable<IngredientCategoryDto>? Categories { get; set; }

    protected override async Task OnInitializedAsync()
    {
        IngredientDtos = (await IngredientService.GetAllIngredientsAsync()).ToList();
        Categories = await IngredientService.GetAllIngredientCategoriesAsync();
    }

    private async Task SaveIngredient(IngredientDto ingredient)
    {
        try
        {
            if(ingredient.Id > 0)
            {
                await IngredientService.UpdateIngredientAsync(ingredient);
            }
            else
            {
                ingredient.Id = await IngredientService.AddIngredientAsync(ingredient);
            }
            Snackbar.Add("Sparat", Severity.Success);
        }
        catch (Exception ex)
        {
            Snackbar.Add("Kunde inte spara", Severity.Error);
        }
    }

    private void AddIngredient()
    {
        if (IngredientDtos == null)
            return;

        IngredientDto ingredient = new()
        {
            Id = 0,
            IngredientCategoryId = 1,
        };

        IngredientDtos.Insert(0, ingredient);
    }

    private async Task DeleteIngredient(IngredientDto ingredient)
    {
        var confirmed = await DialogService.ShowMessageBox(
            title: "Ta bort",
            message: "Är du säker på att du vill ta bort ingrediensen? Om den används i ett recept kommer det inte att gå.",
            yesText: "Ta bort",
            cancelText: "Avbryt",
            options: new DialogOptions { MaxWidth = MaxWidth.ExtraSmall }
        );

        if (confirmed != true) return;

        try
        {
            if (ingredient.Id > 0)
            {
                var deleted = await IngredientService.DeleteIngredientAsync(ingredient.Id);
                if (deleted)
                {
                    Snackbar.Add("Borttagen", Severity.Success);
                    IngredientDtos!.Remove(ingredient);
                }
                else
                {
                    Snackbar.Add("Kunde inte ta bort", Severity.Error);
                }
            }
        }
        catch (Exception)
        {
            Snackbar.Add("Något gick fel", Severity.Error);
        }
    }
}
