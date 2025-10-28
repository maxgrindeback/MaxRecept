using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class RecipeTags : ComponentBase
{
	[Inject] public required IRecipeTagService RecipeTagService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }

    private List<RecipeTagDto>? TagDtos { get; set; }

    protected override async Task OnInitializedAsync()
    {
        TagDtos = (await RecipeTagService.GetAllRecipeTagsAsync()).ToList();
    }

    private async Task SaveTag(RecipeTagDto tag)
    {
        try
        {
            if(tag.Id > 0)
            {
                await RecipeTagService.UpdateRecipeTagAsync(tag);
            }
            else
            {
                tag.Id = await RecipeTagService.AddRecipeTagAsync(tag);
            }
            Snackbar.Add("Sparat", Severity.Success);
        }
        catch (Exception)
        {
            Snackbar.Add("Kunde inte spara", Severity.Error);
        }
    }

    private void AddTag()
    {
        if (TagDtos == null)
            return;

        RecipeTagDto tag = new()
        {
            Id = 0
        };

        TagDtos.Insert(0, tag);
    }

    private async Task DeleteTag(RecipeTagDto tag)
    {
        var confirmed = await DialogService.ShowMessageBox(
            title: "Ta bort",
            message: "Är du säker på att du vill ta bort taggen? Om den används i ett recept kommer det inte att gå.",
            yesText: "Ta bort",
            cancelText: "Avbryt",
            options: new DialogOptions { MaxWidth = MaxWidth.ExtraSmall }
        );

        if (confirmed != true) return;

        try
        {
            if (tag.Id > 0)
            {
                if (await RecipeTagService.DeleteRecipeTagAsync(tag.Id))
                {
                    Snackbar.Add("Borttagen", Severity.Success);
                    TagDtos!.Remove(tag);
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
