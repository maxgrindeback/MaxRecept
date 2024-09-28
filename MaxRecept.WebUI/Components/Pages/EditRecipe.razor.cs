using MaxRecept.Application.DTOs;
using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using static System.Net.WebRequestMethods;

namespace MaxRecept.WebUI.Components.Pages;

public partial class EditRecipe : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService{ get; set; }

	[Parameter]
	public int Id { get; set; }

	public int selectedIngredientId;
	string? stringValue;
	string teststring = "test2";
	Option<string> selectedStringOption = default!;
	string? intValue;
	Option<int>? selectedIntOption;
	public string test = "test";
	public string selectedIngredientName = string.Empty;
	IEnumerable<AutocompleteOption> SelectedItems = Array.Empty<AutocompleteOption>();
	//IEnumerable<Option> availableIngredients = Array.Empty<AutocompleteOption>();
	Option<string> availableIngredients = default!;
	List<Option<string>> stringOptions = new()
		{
		//	{ new Option<string> { Value = "1", Text = "Salt" } },
		//	{ new Option<string> { Value = "2", Text = "Peppar"} },
		//	{ new Option<string> { Value = "3", Text = "Olja" } },
		//	{ new Option<string> { Value = "4", Text = "Vatten" } },
		//	{ new Option<string> { Value = "5", Text = "Mjölk" } },
		//	{ new Option<string> { Value = "6", Text = "Mjöl" } }

		};
	public RecipeViewModel? Model { get; set; }

	protected override async Task OnInitializedAsync()
	{
		Model = await RecipeService.GetRecipeByIdAsync(Id);
		//availableIngredients = new List<AutocompleteOption>
		//	{
		//		new AutocompleteOption("1", "Salt"),
		//		new AutocompleteOption("2", "Peppar"),
		//		new AutocompleteOption("3", "Olja"),
		//		new AutocompleteOption("4", "Vatten"),
		//		new AutocompleteOption("5", "Mjölk"),
		//		new AutocompleteOption("6", "Mjöl")
		//	};
		//List<Option<string>> stringOptions = new()
		//{
		//	{ new Option<string> { Value = "1", Text = "Salt" } },
		//	{ new Option<string> { Value = "2", Text = "Peppar"} },
		//	{ new Option<string> { Value = "3", Text = "Olja" } },
		//	{ new Option<string> { Value = "4", Text = "Vatten" } },
		//	{ new Option<string> { Value = "5", Text = "Mjölk" } },
		//	{ new Option<string> { Value = "6", Text = "Mjöl" } }

		//};
	}

	// Method to handle the ingredient addition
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
	private async Task OnSearchAsync(/*OptionsSearchEventArgs<AutocompleteOption> e*//*tring term*//*ChangeEventArgs e*/)
	{
		//var allIngredients = new List<AutocompleteOption>
		//	{
		//		new AutocompleteOption("1", "Salt"),
		//		new AutocompleteOption("2", "Peppar"),
		//		new AutocompleteOption("3", "Olja"),
		//		new AutocompleteOption("4", "Vatten"),
		//		new AutocompleteOption("5", "Mjölk"),
		//		new AutocompleteOption("6", "Mjöl")
		//	};
		List<Option<string>> stringOptions2 = new()
		{
				{ new Option<string> { Value = "1", Text = "Salt" } },
				{ new Option<string> { Value = "2", Text = "Peppar"} },
				{ new Option<string> { Value = "3", Text = "Olja" } },
				{ new Option<string> { Value = "4", Text = "Vatten" } },
				{ new Option<string> { Value = "5", Text = "Mjölk" } },
				{ new Option<string> { Value = "6", Text = "Mjöl" } }

		};
		stringOptions = stringOptions2.Where(t => t.Text.Contains(/*e.Value.ToString()*/teststring)).ToList();
		//stringOptions = new()
		//{
		//		{ new Option<string> { Value = "1", Text = "Salt" } },
		//		{ new Option<string> { Value = "2", Text = "Peppar"} },
		//		{ new Option<string> { Value = "3", Text = "Olja" } },
		//		{ new Option<string> { Value = "4", Text = "Vatten" } },
		//		{ new Option<string> { Value = "5", Text = "Mjölk" } },
		//		{ new Option<string> { Value = "6", Text = "Mjöl" } }

		//};

		test = teststring;
		StateHasChanged();
		//e.Items = allIngredients;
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
	//List<AutocompleteOption>? customers;
	//string? selectedCustomerId;
	//string? selectedCustomerName;
	//string? filter;

	//async Task HandleInput(ChangeEventArgs e)
	//{
	//	filter = e.Value?.ToString();
	//	if (filter?.Length > 2)
	//	{
	//		customers = new List<AutocompleteOption>
	//		{
	//			new AutocompleteOption("1", "Salt"),
	//			new AutocompleteOption("2", "Peppar"),
	//			new AutocompleteOption("3", "Olja"),
	//			new AutocompleteOption("4", "Vatten"),
	//			new AutocompleteOption("5", "Mjölk"),
	//			new AutocompleteOption("6", "Mjöl")
	//		};
	//	}
	//	else
	//	{
	//		customers = null;
	//		selectedCustomerName = selectedCustomerId = null;
	//	}
	//}

	//void SelectCustomer(string id)
	//{
	//	selectedCustomerId = id;
	//	selectedCustomerName = customers!.First(c => c.Id.Equals(selectedCustomerId)).Label;
	//	customers = null;
	//}
}
