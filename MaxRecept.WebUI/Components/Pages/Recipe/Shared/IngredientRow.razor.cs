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
	[Parameter] public int Servings { get; set; }
	[Parameter] public string SelectedServings { get; set; } = string.Empty;
	[Parameter] public EventCallback<RecipeIngredientViewModel> RefreshParentState { get; set; }

	private IEnumerable<UnitViewModel> availableUnits = [];
	private string selectedUnitId = string.Empty;

	protected override async Task OnInitializedAsync()
	{
		if(Ingredient.Unit!.Type != UnitType.Other && Ingredient.Unit.ConversionFactor > 0)
		{
			availableUnits = await RecipeService.GetUnitsWithUnitType(Ingredient.Unit!.Type);
			selectedUnitId = Ingredient.Unit!.Id.ToString();
		}
	}

	private void OnUnitChanged(ChangeEventArgs e)
	{
		selectedUnitId = e.Value?.ToString() ?? "";
		Ingredient.SelectedUnit = availableUnits.FirstOrDefault(u => u.Id.ToString() == selectedUnitId);
		Ingredient.SelectedQuantity = UnitConvert.ConvertBetweenUnits(Ingredient.Quantity, Ingredient.Unit!, Ingredient.SelectedUnit!); // TODO multiplicera med selectedservings
		RefreshParentState.InvokeAsync();
	}
}