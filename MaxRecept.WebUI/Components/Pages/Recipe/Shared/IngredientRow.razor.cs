using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public class IngredientDisplayInfo
{
    public int IngredientId { get; set; }
    public double DisplayQuantity { get; set; }
    public UnitDto DisplayUnit { get; set; } = default!;
}

public partial class IngredientRow : ComponentBase
{
	[Inject] public required IUnitService UnitService { get; set; }
	[Parameter] public required RecipeIngredientDto Ingredient { get; set; }
    [Parameter] public required int BaseServings { get; set; }
    [Parameter] public required int SelectedServings { get; set; }
    [Parameter] public bool EditUnitMode { get; set; }
    [Parameter] public EventCallback<IngredientDisplayInfo> OnDisplayInfoChanged { get; set; }


    private IEnumerable<UnitDto> _availableUnits = [];
	private string _selectedUnitId = "";
    private UnitDto _selectedUnit = default!;
    private double _selectedQuantity;
    private IngredientDisplayInfo? _lastReported;

    protected override async Task OnInitializedAsync()
	{
        _selectedUnit = Ingredient.Unit!;
        _selectedUnitId = _selectedUnit.Id.ToString();
        _selectedQuantity = Ingredient.Quantity;

        if (_selectedUnit.Type != UnitType.Other && _selectedUnit.ConversionFactor > 0)
        {
            _availableUnits = await UnitService.GetUnitsWithUnitType(_selectedUnit.Type);
        }

        _lastReported = new IngredientDisplayInfo
        {
            IngredientId = Ingredient.Id,
            DisplayQuantity = Ingredient.Quantity,
            DisplayUnit = Ingredient.Unit!
        };
    }

    private async Task OnUnitChanged(ChangeEventArgs e)
	{
        _selectedUnitId = e.Value?.ToString() ?? "";
        _selectedUnit = _availableUnits.First(u => u.Id.ToString() == _selectedUnitId);
        await ComputeAndReportAsync();
    }

    protected override async Task OnParametersSetAsync()
    {
        // Recalculate values when SelectedServings has changed
        await ComputeAndReportAsync();
    }

    private async Task ComputeAndReportAsync()
    {
        // Calculating the quantity based on selected unit and servings
        _selectedQuantity = _selectedUnit.Id == Ingredient.Unit!.Id
            ? Ingredient.Quantity * SelectedServings / BaseServings
            : UnitConvert.ConvertBetweenUnits(
                Ingredient.Quantity,
                Ingredient.Unit,
                _selectedUnit
              ) * SelectedServings / BaseServings;

        // Prepare display info
        var current = new IngredientDisplayInfo
        {
            IngredientId = Ingredient.Id,
            DisplayQuantity = _selectedQuantity,
            DisplayUnit = _selectedUnit
        };

        // Only push it upstream if quantity or unit changed
        var oldRounded = Math.Round(_lastReported!.DisplayQuantity, 2);
        var newRounded = Math.Round(current.DisplayQuantity, 2);

        if (oldRounded != newRounded || _lastReported!.DisplayUnit.Id != current.DisplayUnit.Id)
        {
            _lastReported = current;
            await OnDisplayInfoChanged.InvokeAsync(current);
            StateHasChanged();
        }
    }
}