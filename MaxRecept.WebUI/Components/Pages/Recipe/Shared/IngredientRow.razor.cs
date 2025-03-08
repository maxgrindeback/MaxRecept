using MaxRecept.Application.Services;
using MaxRecept.Domain.Enums;
using MaxRecept.Domain.Models;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class IngredientRow : ComponentBase
{
	[Inject] public required IRecipeService RecipeService { get; set; }
	[Parameter] public required RecipeIngredient Ingredient { get; set; }
	[Parameter] public EventCallback<RecipeIngredient> UpdateQuantities { get; set; }
	[Parameter] public bool EditUnitMode { get; set; }

	private IEnumerable<Unit> availableUnits = [];
	private string selectedUnitId = string.Empty;

	protected override async Task OnInitializedAsync()
	{
		if (Ingredient.Unit!.Type != UnitType.Other && Ingredient.Unit.ConversionFactor > 0)
		{
			availableUnits = await RecipeService.GetUnitsWithUnitType(Ingredient.Unit!.Type);
			selectedUnitId = Ingredient.Unit!.Id.ToString();
		}
	}

	private void OnUnitChanged(ChangeEventArgs e)
	{
		selectedUnitId = e.Value?.ToString() ?? "";
		Ingredient.SelectedUnit = availableUnits.FirstOrDefault(u => u.Id.ToString() == selectedUnitId);
		UpdateQuantities.InvokeAsync();
	}
}