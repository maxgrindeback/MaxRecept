using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Pages.Admin;

public partial class Units : ComponentBase
{
	[Inject] public required IUnitService UnitService { get; set; }
    [Inject] public required IDialogService DialogService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }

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
            Snackbar.Add("Sparat", Severity.Success);
        }
        catch (Exception ex)
        {
            Snackbar.Add("Kunde inte spara", Severity.Error);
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
        var confirmed = await DialogService.ShowMessageBox(
            title: "Ta bort",
            message: "Är du säker på att du vill ta bort måttenheten? Om den används i ett recept kommer det inte att gå.",
            yesText: "Ta bort",
            cancelText: "Avbryt",
            options: new DialogOptions { MaxWidth = MaxWidth.ExtraSmall }
        );

        if (confirmed != true) return;

        try
        {
            if (unit.Id > 0)
            {
                var deleted = await UnitService.DeleteUnitAsync(unit.Id);
                if (deleted)
                {
                    Snackbar.Add("Borttagen", Severity.Success);
                    UnitDtos!.Remove(unit);
                }
                else
                {
                    Snackbar.Add("Kunde inte ta bort", Severity.Error);
                }
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add("Något gick fel", Severity.Error);
        }
    }
}
