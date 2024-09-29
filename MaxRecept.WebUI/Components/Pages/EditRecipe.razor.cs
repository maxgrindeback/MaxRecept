using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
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

	protected override async Task OnInitializedAsync()
	{
		Model = await RecipeService.GetRecipeByIdAsync(Id);
	}
	private void AddIngredient()
	{
		if (!string.IsNullOrEmpty(selectedIngredientName))
		{
			// Create a new RecipeIngredientViewModel based on the selected item
			var selectedIngredient = new IngredientAsIngredientViewModel
			{
				Ingredient = new IngredientViewModel { Name = selectedIngredientName },
				Quantity = 1, // Default value; can be changed by the user
				Unit = new UnitViewModel { Name = "st" } // Default unit; this can be dynamically chosen or set by the user
			};

			// Add it to the list
			var updatedIngredients = Model.RecipeIngredients.ToList();
			updatedIngredients.Add(selectedIngredient);
			Model.RecipeIngredients = updatedIngredients;

			// Clear the selected ingredient name after adding it to the list
			selectedIngredientName = string.Empty;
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
	private async Task OnSelectAsync(AutocompleteOption e)
	{
		var newIngredient = new IngredientViewModel
		{
			Id = int.Parse(e.Id),
			Name = e.Label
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
			Quantity = 2,
			Unit = newUnit,
			Ingredient = newIngredient
		};
		Model.RecipeIngredients.Add(newIngredientAsIngredient);
	}
}
