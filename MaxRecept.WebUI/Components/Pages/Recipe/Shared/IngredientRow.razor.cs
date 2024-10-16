using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.Enums;
using MaxRecept.WebUI.Utilities;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class IngredientRow : ComponentBase
{
	[Inject] public required IRecipeService RecipeService { get; set; }

	[Parameter] public required RecipeIngredientViewModel Ingredient { get; set; }
	[Parameter] public EventCallback<RecipeIngredientViewModel> UpdateQuantities { get; set; }

	private IEnumerable<UnitViewModel> availableUnits = [];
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