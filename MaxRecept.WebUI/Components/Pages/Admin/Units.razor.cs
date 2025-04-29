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

    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private List<AdminUnitViewModel>? UnitViewModels { get; set; }

    protected override async Task OnInitializedAsync()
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
                await UnitService.AddUnitAsync(unit.Adapt<UnitDto>());
            }
            unit.HasUnsavedChanges = false;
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
            HasUnsavedChanges = true
        };

        UnitViewModels.Insert(0, unit);
    }

    private static void SetUnsavedChanges(AdminUnitViewModel unit)
    {
        unit.HasUnsavedChanges = true;
    }
}
