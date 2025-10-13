using Mapster;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Units : ComponentBase
{
	[Inject] public required IUnitService UnitService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }


    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private List<AdminUnitViewModel>? UnitViewModels { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    private async Task RefreshData()
    {
        var units = await UnitService.GetAllUnitsAsync();
        UnitViewModels = units.Adapt<List<AdminUnitViewModel>>();
    }

    private async Task SaveUnit(AdminUnitViewModel unit)
    {
        try
        {
            if(unit.Id > 0)
            {
                await UnitService.UpdateUnitAsync(unit.Adapt<UnitDto>());
            }
            else
            {
                unit.Id = await UnitService.AddUnitAsync(unit.Adapt<UnitDto>());
            }
            //unit.HasUnsavedChanges = false;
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

    private void AddUnit()
    {
        if (UnitViewModels == null)
            return;

        AdminUnitViewModel unit = new()
        {
            Id = 0,
            Type = Domain.Enums.UnitType.Other,
            //HasUnsavedChanges = true
        };

        UnitViewModels.Insert(0, unit);
    }
    
    private async Task DeleteUnit(AdminUnitViewModel unit)
    {
        var dialog = await DialogService.ShowConfirmationAsync("Är du säker på att du vill ta bort raden? <br />Om den används i ett recept kommer det att misslyckas.", "Ja", "Nej", "Ta bort rad?");

        if ((await dialog.Result).Cancelled)
        {
            return;
        }

        try
        {
            if (unit.Id > 0)
            {
                var deleted = await UnitService.DeleteUnitAsync(unit.Id);
                if (deleted)
                {
                    ToastService.ShowToast(
                        ToastIntent.Success,
                        "Borttagen",
                        3000
                    );
                    UnitViewModels!.Remove(unit);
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

    //private static void SetUnsavedChanges(AdminUnitViewModel unit)
    //{
    //    unit.HasUnsavedChanges = true;
    //}
}
