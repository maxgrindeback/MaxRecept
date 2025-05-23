using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class IngredientRow : ComponentBase
{
	[Inject] public required IUnitService UnitService { get; set; }
	[Parameter] public required RecipeIngredientDto Ingredient { get; set; }
    [Parameter] public required int BaseServings { get; set; }
    [Parameter] public required int SelectedServings { get; set; }
    [Parameter] public bool EditUnitMode { get; set; }
    [Parameter] public EventCallback<IngredientDisplayInfo> OnDisplayInfoChanged { get; set; }


    private IEnumerable<UnitDto> availableUnits = [];
	private string _selectedUnitId = string.Empty;
    private UnitDto? SelectedUnit { get; set; }
    private double SelectedQuantity { get; set; }

    // Store the previous parameters to detect changes
    private int _previousSelectedServings;
    private bool _previousEditUnitMode;

    protected override async Task OnInitializedAsync()
	{
		if (Ingredient.Unit!.Type != UnitType.Other && Ingredient.Unit.ConversionFactor > 0)
		{
			availableUnits = await UnitService.GetUnitsWithUnitType(Ingredient.Unit!.Type);
            SelectedUnit = Ingredient.Unit;
            _selectedUnitId = Ingredient.Unit!.Id.ToString();
            SelectedQuantity = Ingredient.Quantity;
		}

        // Set initial values for tracking changes
        _previousSelectedServings = SelectedServings;
        _previousEditUnitMode = EditUnitMode;

        await ComputeQuantity();
    }
    protected override async Task OnParametersSetAsync()
    {
        if (SelectedServings != _previousSelectedServings || EditUnitMode != _previousEditUnitMode)
        {
            _previousSelectedServings = SelectedServings;
            _previousEditUnitMode = EditUnitMode;
            await ComputeQuantity();
        }
    }

    private async Task OnUnitChanged(ChangeEventArgs e)
	{
        _selectedUnitId = e.Value?.ToString() ?? "";
        SelectedUnit = availableUnits.FirstOrDefault(u => u.Id.ToString() == _selectedUnitId);
        await ComputeQuantity();
    }

    private async Task ComputeQuantity()
    {
        if (SelectedUnit == null || Ingredient.Unit!.ConversionFactor <= 0)
        {
            SelectedQuantity = Ingredient.Quantity * SelectedServings / BaseServings;
        }
        else
        {
            var converted = UnitConvert.ConvertBetweenUnits(
                              Ingredient.Quantity,
                              Ingredient.Unit,
                              SelectedUnit);
            SelectedQuantity = converted * SelectedServings / BaseServings;
        }

        // Report the calculated display info to the parent
        if (SelectedUnit != null)
        {
            var displayInfo = new IngredientDisplayInfo
            {
                IngredientId = Ingredient.Id,
                DisplayQuantity = SelectedQuantity,
                DisplayUnit = SelectedUnit
            };

            await OnDisplayInfoChanged.InvokeAsync(displayInfo);
        }
        StateHasChanged();
    }
}