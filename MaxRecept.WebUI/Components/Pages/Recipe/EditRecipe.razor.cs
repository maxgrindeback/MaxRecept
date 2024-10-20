using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class EditRecipe : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService { get; set; }

    [Parameter]
    public int Id { get; set; }

    public RecipeViewModel? Model { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Model = await RecipeService.GetRecipeByIdAsync(Id);
    }

    private void AddRow(bool isRecipe = false)
    {
        var newUnit = new UnitViewModel
        {
            Id = -1
        };
        if (isRecipe)
        {
			var newRecipe = new RecipeViewModel
			{
				Id = -1
			};

			var newIngredientAsIngredient = new RecipeAsIngredientViewModel
			{
				Id = -1,
				Unit = newUnit,
				UsedRecipe = newRecipe
			};
			Model!.RecipeIngredients.Add(newIngredientAsIngredient);
		}
        else
        {
			var newIngredient = new IngredientViewModel
			{
				Id = -1
			};

			var newIngredientAsIngredient = new IngredientAsIngredientViewModel
            {
                Id = -1,
                Unit = newUnit,
                Ingredient = newIngredient
            };
            Model!.RecipeIngredients.Add(newIngredientAsIngredient);
        }
    }
    private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }
        e.Items = await RecipeService.IngredientAutocomplete(e.Text);

    }
    private async Task OnRecipeSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }
        e.Items = await RecipeService.RecipeAutocomplete(e.Text);

    }
    private async Task OnUnitSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        e.Items = await RecipeService.UnitAutocomplete(e.Text);
    }
    private Func<OptionsSearchEventArgs<AutocompleteOption>, Task> GetIngredientSearchMethod(object ingredientCol)
    {
        if (ingredientCol is RecipeAsIngredientViewModel)
        {
            return OnRecipeSearchAsync;
        }
        else if (ingredientCol is IngredientAsIngredientViewModel)
        {
            return OnIngredientSearchAsync;
        }
        else return null;
    }
	private async Task OnSelectUnitAsync((RecipeIngredientViewModel unit, int id, string label) args)
    {
		//args.Item.Unit = args.id > 0 ? await RecipeService.GetUnitByIdAsync(args.id) : null; TODO kolla att det är positivt när inga negativa värden finns i testdatan
		args.unit.Unit = args.id !=  0 ? await RecipeService.GetUnitByIdAsync(args.id) : null;
		StateHasChanged();
	}
	private async Task OnSelectIngredientAsync((RecipeIngredientViewModel ingredient, int id, string label) args)
	{
		if (args.ingredient is RecipeAsIngredientViewModel recipeAsIngredient)
        {
			recipeAsIngredient.UsedRecipe = new RecipeViewModel() { Id = Id, Name = args.label };
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
		else if (args.ingredient is IngredientAsIngredientViewModel ingredientAsIngredient)
        {
			ingredientAsIngredient.Ingredient = args.id != 0 ? await RecipeService.GetIngredientByIdAsync(args.id) : null;
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
	}
}