using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages;

public partial class EditRecipe : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService{ get; set; }

	[Parameter]
	public int Id { get; set; }

	public int selectedIngredientId;
	public string selectedIngredientName = string.Empty;
	IEnumerable<AutocompleteOption> SelectedItems = Array.Empty<AutocompleteOption>();
	public RecipeViewModel? Model { get; set; }

	FluentDataGrid<RecipeIngredientViewModel> ingredientGrid;
	private Dictionary<int, CustomAutocomplete> ingredientAutocompleteRefs = new();
	private Dictionary<int, CustomAutocomplete> unitAutocompleteRefs = new();

	protected override async Task OnInitializedAsync()
	{
		Model = await RecipeService.GetRecipeByIdAsync(Id);
	}
	private void AddIngredient()
	{
		if (!string.IsNullOrEmpty(selectedIngredientName))
		{
			var selectedIngredient = new IngredientAsIngredientViewModel
			{
				Ingredient = new IngredientViewModel { Name = selectedIngredientName },
				Quantity = 1,
				Unit = new UnitViewModel { Name = "st" }
			};

			var updatedIngredients = Model.RecipeIngredients.ToList();
			updatedIngredients.Add(selectedIngredient);
			Model.RecipeIngredients = updatedIngredients;
			selectedIngredientName = string.Empty;
		}
	}

	private void UpdateIngredients()
	{
		foreach (var recipeIngredient in Model.RecipeIngredients)
		{
			// Retrieve selected ingredient options
			if (ingredientAutocompleteRefs.TryGetValue(recipeIngredient.Id, out var ingredientAutocomplete))
			{
				var selectedIngredient = ingredientAutocomplete?.SelectedItems.FirstOrDefault();
				(recipeIngredient as IngredientAsIngredientViewModel).Ingredient.Id = int.Parse(selectedIngredient?.Id);
				(recipeIngredient as IngredientAsIngredientViewModel).Ingredient.Name = selectedIngredient?.Label;
			}

			// Retrieve selected unit options
			if (unitAutocompleteRefs.TryGetValue(recipeIngredient.Id, out var unitAutocomplete))
			{
				var selectedUnit = unitAutocomplete?.SelectedItems.FirstOrDefault();
				(recipeIngredient as IngredientAsIngredientViewModel).Unit.Id = int.Parse(selectedUnit?.Id);
				(recipeIngredient as IngredientAsIngredientViewModel).Unit.Name = selectedUnit?.Label;
			}
		}
	}
	private void AddRow()
	{
		var newIngredient = new IngredientViewModel
		{
			Id = -1
		};
		var newUnit = new UnitViewModel
		{
			Id = -1,
			Name = "test",
			ConversionFactor = 2,
			Type = Domain.Enums.UnitType.Mass
		};
		var newIngredientAsIngredient = new IngredientAsIngredientViewModel
		{
			Id = -1,
			Unit = newUnit,
			Ingredient = newIngredient
		};
		Model.RecipeIngredients.Add(newIngredientAsIngredient);
		ingredientGrid.RefreshDataAsync();
	}
	private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
	{
		if(e.Text.Length < 1)
		{
			e.Items = null;
			return;
		}
		e.Items = await RecipeService.IngredientAutocomplete(e.Text);

	}
	private async Task OnUnitSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
	{
		e.Items = await RecipeService.UnitAutocomplete(e.Text);
	}
}
