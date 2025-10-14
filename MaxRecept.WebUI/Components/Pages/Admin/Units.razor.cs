using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Units : ComponentBase
{
	[Inject] public required IUnitService UnitService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }


    private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };

    private List<UnitDto>? UnitDtos { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await RefreshData();
    }

    private async Task RefreshData()
    {
        UnitDtos = (await UnitService.GetAllUnitsAsync()).ToList();
    }

    private async Task SaveUnit(UnitDto unit)
    {
        try
        {
            if(unit.Id > 0)
            {
                await UnitService.UpdateUnitAsync(unit);
            }
            else
            {
                unit.Id = await UnitService.AddUnitAsync(unit);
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

    private void AddUnit()
    {
        if (UnitDtos == null)
            return;

        UnitDto unit = new()
        {
            Id = 0,
            Type = Domain.Enums.UnitType.Other,
        };

        UnitDtos.Insert(0, unit);
    }
    
    private async Task DeleteUnit(UnitDto unit)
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
                    UnitDtos!.Remove(unit);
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
