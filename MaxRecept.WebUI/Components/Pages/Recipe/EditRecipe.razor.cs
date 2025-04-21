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

    public Domain.Models.EditRecipe? Recipe { get; set; }
    private IEnumerable<AutocompleteOption> SelectedRecipeTags
    {
        get => Recipe!.RecipeTags.Select(tag => new AutocompleteOption(tag.Id.ToString(), tag.TagName ?? "", null));
    }

    private Task OnRecipeTagsChanged(IEnumerable<AutocompleteOption> selectedOptions)
    {
        Recipe!.RecipeTags = selectedOptions
            .Select(opt => new RecipeTag { Id = int.Parse(opt.Id), TagName = opt.Label })
            .ToList();

        return Task.CompletedTask;
    }


    protected override async Task OnInitializedAsync()
    {
        if(Id == null)
        {
            // Default values for new recipe
            Recipe = new Domain.Models.EditRecipe()
            {
                //Instruction = new Instruction(),
                Instructions = [new Instruction { Steps = [new Step { StepNumber = 1 }] }],
                RecipeIngredientSets = [new()],
                CreatedByUserId = await IdentityService.GetUserIdAsync() ?? ""
            };
            AddRow(Recipe.RecipeIngredientSets.First(), false);
        }
        else
        {
            Recipe = await RecipeService.GetEditRecipeByIdAsync(Id.Value);
        }
    }

    private async void SaveRecipe()
    {
        if (Id > 0)
        {
            await RecipeService.UpdateRecipeAsync(Recipe!);
        }
        else
        {
            await RecipeService.AddRecipeAsync(Recipe!);
        }
    }


    private void AddRow(RecipeIngredientSet ingredientSet, bool isRecipe = false)
    {
        var newUnit = new Unit();
        if (isRecipe)
        {
			var newRecipe = new Domain.Models.ViewRecipe
			{
                Instructions = new List<Instruction> { new Instruction() }
			};

			var newIngredientAsIngredient = new RecipeAsIngredient
			{
				Unit = newUnit,
				UsedRecipe = newRecipe
			};
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
		}
        else
        {
			var newIngredientAsIngredient = new IngredientAsIngredient
            {
                Unit = newUnit,
                Ingredient = new Ingredient()
            };
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
        }
    }
    
    private void AddStep(Instruction instruction)
    {
        instruction.Steps.Add(new Step()
        {
			StepNumber = instruction.Steps.Count() + 1
		});
    }
    
    private void AddInstruction()
    {
        Recipe!.Instructions.Add(new Instruction()
        {
            Steps = [new Step { StepNumber = 1}]
        });
    }
    private void AddIngredientSet()
    {
        Recipe!.RecipeIngredientSets.Add(new RecipeIngredientSet { RecipeIngredients = [new IngredientAsIngredient() ] });
    }
    private void AddImage()
    {
        Recipe!.Images.Add(new Image());
    }
    private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        var items = await RecipeService.IngredientAutocomplete(e.Text);

        if (items.FirstOrDefault()?.Category != null)
        {
            // Group items by category
            items = items
                .GroupBy(item => item.Category)
                .SelectMany(group =>
                {
                    var header = new AutocompleteOption("", "", group.Key) { IsGroupHeader = true };
                    var items = group.Select(item => item);
                    return new[] { header }.Concat(items);
                });
        }

        e.Items = items;
    }
    private async Task OnRecipeSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        var items = await RecipeService.RecipeAutocomplete(e.Text);

        if (items.FirstOrDefault()?.Category != null)
        {
            // Group items by category
            items = items
                .GroupBy(item => item.Category)
                .SelectMany(group =>
                {
                    var header = new AutocompleteOption("", "", group.Key) { IsGroupHeader = true };
                    var items = group.Select(item => item);
                    return new[] { header }.Concat(items);
                });
        }

        e.Items = items;
    }
    private async Task OnUnitSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        var items = await RecipeService.UnitAutocomplete(e.Text);

        if(items.FirstOrDefault()?.Category != null)
        {
            // Group items by category
            items = items
                .GroupBy(item => item.Category)
                .SelectMany(group =>
                {
                    var header = new AutocompleteOption("", "", group.Key) { IsGroupHeader = true };
                    var items = group.Select(item => item);
                    return new[] { header }.Concat(items);
                });
        }

        e.Items = items;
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
			recipeAsIngredient.UsedRecipe = new Domain.Models.ViewRecipe() { Id = args.id, Name = args.label, Instructions = [new()] };
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
		else if (args.ingredient is IngredientAsIngredient ingredientAsIngredient)
        {
			ingredientAsIngredient.Ingredient = args.id != 0 ? await RecipeService.GetIngredientByIdAsync(args.id) : null;
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
	}
    private async Task OnRecipeTagSearchAsync(OptionsSearchEventArgs<AutocompleteOption> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }
        e.Items = await RecipeService.RecipeTagAutocomplete(e.Text);
    }
}