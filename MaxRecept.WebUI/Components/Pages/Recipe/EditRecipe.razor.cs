using MaxRecept.Application.Services;
using MaxRecept.Domain.DTOs;
using MaxRecept.Domain.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class EditRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }

    [Inject] public required IIdentityService IdentityService { get; set; }

    [Parameter] public int? Id { get; set; }

    public Domain.Models.Recipe? Recipe { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if(Id == null)
        {
            Recipe = new Domain.Models.Recipe()
            {
                //Instruction = new Instruction(),
                Instructions = new List<Instruction> { new Instruction() },
                CreatedByUserId = await IdentityService.GetUserIdAsync() ?? ""
            };
        }
        else
        {
            Recipe = await RecipeService.GetRecipeByIdAsync(Id.Value);
        }
    }

    private async void SaveRecipe()
    {
        if(Id > 0)
        {
            await RecipeService.UpdateRecipeAsync(Recipe);
        }
        else
        {
            await RecipeService.AddRecipeAsync(Recipe);
        }
    }


	private void AddRow(bool isRecipe = false)
    {
        var newUnit = new Unit();
        if (isRecipe)
        {
			var newRecipe = new Domain.Models.Recipe
			{
                //Instruction = new Instruction()
                Instructions = new List<Instruction> { new Instruction() }
			};

			var newIngredientAsIngredient = new RecipeAsIngredient
			{
				Unit = newUnit,
				UsedRecipe = newRecipe
			};
			Recipe!.RecipeIngredientSets.First().RecipeIngredients.Add(newIngredientAsIngredient); // TODO inte bara första
		}
        else
        {
			var newIngredientAsIngredient = new IngredientAsIngredient
            {
                Unit = newUnit,
                Ingredient = new Ingredient()
            };
            Recipe!.RecipeIngredientSets.First().RecipeIngredients.Add(newIngredientAsIngredient); // TODO inte bara första
        }
    }
    
    private void AddStep()
    {
        // TODO: include all instructions
        Recipe.Instructions.First().Steps.Add(new Step()
        {
			StepNumber = Recipe.Instructions.First().Steps.Count() + 1
		});
    }
    private void AddImage()
    {
        Recipe.Images.Add(new Image());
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
        if (ingredientCol is RecipeAsIngredient)
        {
            return OnRecipeSearchAsync;
        }
        else if (ingredientCol is IngredientAsIngredient)
        {
            return OnIngredientSearchAsync;
        }
        else return null;
    }
	private async Task OnSelectUnitAsync((RecipeIngredient unit, int id, string label) args)
    {
		//args.Item.Unit = args.id > 0 ? await RecipeService.GetUnitByIdAsync(args.id) : null; TODO kolla att det är positivt när inga negativa värden finns i testdatan
		args.unit.Unit = args.id !=  0 ? await RecipeService.GetUnitByIdAsync(args.id) : null;
		StateHasChanged();
	}
	private async Task OnSelectIngredientAsync((RecipeIngredient ingredient, int id, string label) args)
	{
		if (args.ingredient is RecipeAsIngredient recipeAsIngredient)
        {
			recipeAsIngredient.UsedRecipe = new Domain.Models.Recipe() { Id = args.id, Name = args.label, Instructions = [new()] };
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
		else if (args.ingredient is IngredientAsIngredient ingredientAsIngredient)
        {
			ingredientAsIngredient.Ingredient = args.id != 0 ? await RecipeService.GetIngredientByIdAsync(args.id) : null;
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
	}
}