using Mapster;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class RecipeTags : ComponentBase
{
	[Inject] public required IRecipeTagService RecipeTagService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required MudBlazor.IDialogService DialogService { get; set; }
    [Inject] public required Microsoft.FluentUI.AspNetCore.Components.IDialogService DialogServiceOld { get; set; }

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
        var parameters = new MudBlazor.DialogParameters<ConfirmDialog>
        {
            { x => x.ContentText, "Är du säker på att du vill ta bort raden? Om den används i ett recept kommer det att misslyckas." },
            { x => x.ButtonText, "Ta bort" },
            { x => x.Color, MudBlazor.Color.Error }
        };
        var options = new DialogOptions() { CloseButton = true, MaxWidth = MaxWidth.ExtraSmall };
        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Ta bort rad?", parameters, options);

        if (dialog == null || (await dialog.Result).Canceled)
        {
            return; //TODO testa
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
                    TagDtos!.Remove(tag);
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
}
