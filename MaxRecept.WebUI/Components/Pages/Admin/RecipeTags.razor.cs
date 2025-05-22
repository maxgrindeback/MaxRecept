using Mapster;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class RecipeTags : ComponentBase
{
	[Inject] public required IRecipeTagService RecipeTagService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }

    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private List<AdminRecipeTagViewModel>? TagViewModels { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var units = await RecipeTagService.GetAllRecipeTagsAsync();
        TagViewModels = units.Adapt<List<AdminRecipeTagViewModel>>();
    }

    private async Task SaveTag(AdminRecipeTagViewModel tag)
    {
        try
        {
            if(tag.Id > 0)
            {
                await RecipeTagService.UpdateRecipeTagAsync(tag.Adapt<RecipeTagDto>());
            }
            else
            {
                tag.Id = await RecipeTagService.AddRecipeTagAsync(tag.Adapt<RecipeTagDto>());
            }
            tag.HasUnsavedChanges = false;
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

    private void AddTag()
    {
        if (TagViewModels == null)
            return;

        AdminRecipeTagViewModel tag = new()
        {
            Id = 0,
            HasUnsavedChanges = true
        };

        TagViewModels.Insert(0, tag);
    }

    private async Task DeleteTag(AdminRecipeTagViewModel tag)
    {
        var dialog = await DialogService.ShowConfirmationAsync("Är du säker på att du vill ta bort raden? <br />Om den används i ett recept kommer det att misslyckas.", "Ja", "Nej", "Ta bort rad?");

        if ((await dialog.Result).Cancelled)
        {
            return;
        }

        try
        {
            if (tag.Id > 0)
            {
                if (await RecipeTagService.DeleteRecipeTagAsync(tag.Id))
                {
                    ToastService.ShowToast(
                        ToastIntent.Success,
                        "Borttagen",
                        3000
                    );
                    TagViewModels!.Remove(tag);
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

    private static void SetUnsavedChanges(AdminRecipeTagViewModel tag)
    {
        tag.HasUnsavedChanges = true;
    }
}
