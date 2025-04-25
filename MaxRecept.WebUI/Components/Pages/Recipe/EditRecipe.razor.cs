using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class EditRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }

    [Inject] public required IIdentityService IdentityService { get; set; }

    [Parameter] public int? Id { get; set; }

    public Domain.DTOs.EditRecipeDto? Recipe { get; set; }
    private IEnumerable<AutocompleteOptionDto> SelectedRecipeTags
    {
        get => Recipe!.RecipeTags.Select(tag => new AutocompleteOptionDto(tag.Id.ToString(), tag.TagName ?? "", null));
    }

    private Task OnRecipeTagsChanged(IEnumerable<AutocompleteOptionDto> selectedOptions)
    {
        Recipe!.RecipeTags = selectedOptions
            .Select(opt => new RecipeTagDto { Id = int.Parse(opt.Id), TagName = opt.Label })
            .ToList();

        return Task.CompletedTask;
    }


    protected override async Task OnInitializedAsync()
    {
        if(Id == null)
        {
            // Default values for new recipe
            Recipe = new EditRecipeDto()
            {
                //Instruction = new Instruction(),
                Instructions = [new InstructionDto { Steps = [new StepDto { StepNumber = 1 }] }],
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


    private void AddRow(RecipeIngredientSetDto ingredientSet, bool isRecipe = false)
    {
        var newUnit = new UnitDto();
        if (isRecipe)
        {
			var newRecipe = new Domain.DTOs.ViewRecipeDto
			{
                Instructions = new List<InstructionDto> { new InstructionDto() }
			};

			var newIngredientAsIngredient = new RecipeAsIngredientDto
			{
				Unit = newUnit,
				UsedRecipe = newRecipe
			};
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
		}
        else
        {
			var newIngredientAsIngredient = new IngredientAsIngredientDto
            {
                Unit = newUnit,
                Ingredient = new IngredientDto()
            };
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
        }
    }
    
    private void AddStep(InstructionDto instruction)
    {
        instruction.Steps.Add(new StepDto()
        {
			StepNumber = instruction.Steps.Count() + 1
		});
    }
    
    private void AddInstruction()
    {
        Recipe!.Instructions.Add(new InstructionDto()
        {
            Steps = [new StepDto { StepNumber = 1}]
        });
    }
    private void AddIngredientSet()
    {
        Recipe!.RecipeIngredientSets.Add(new RecipeIngredientSetDto { RecipeIngredients = [new IngredientAsIngredientDto() ] });
    }
    private void AddImage()
    {
        Recipe!.Images.Add(new ImageDto());
    }
    private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        e.Items = await RecipeService.IngredientAutocomplete(e.Text);
    }
    private async Task OnRecipeSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        e.Items = await RecipeService.RecipeAutocomplete(e.Text);
    }
    private async Task OnUnitSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        e.Items = await RecipeService.UnitAutocomplete(e.Text);
    }
    private Func<OptionsSearchEventArgs<AutocompleteOptionDto>, Task> GetIngredientSearchMethod(object ingredientCol)
    {
        if (ingredientCol is RecipeAsIngredientDto)
        {
            return OnRecipeSearchAsync;
        }
        else if (ingredientCol is IngredientAsIngredientDto)
        {
            return OnIngredientSearchAsync;
        }
        else return null;
    }
	private async Task OnSelectUnitAsync((RecipeIngredientDto unit, int id, string label) args)
    {
		//args.Item.Unit = args.id > 0 ? await RecipeService.GetUnitByIdAsync(args.id) : null; TODO kolla att det är positivt när inga negativa värden finns i testdatan
		args.unit.Unit = args.id !=  0 ? await RecipeService.GetUnitByIdAsync(args.id) : null;
		StateHasChanged();
	}
	private async Task OnSelectIngredientAsync((RecipeIngredientDto ingredient, int id, string label) args)
	{
		if (args.ingredient is RecipeAsIngredientDto recipeAsIngredient)
        {
			recipeAsIngredient.UsedRecipe = new Domain.DTOs.ViewRecipeDto() { Id = args.id, Name = args.label, Instructions = [new()] };
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
		else if (args.ingredient is IngredientAsIngredientDto ingredientAsIngredient)
        {
			ingredientAsIngredient.Ingredient = args.id != 0 ? await RecipeService.GetIngredientByIdAsync(args.id) : null;
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
	}
    private async Task OnRecipeTagSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }
        e.Items = await RecipeService.RecipeTagAutocomplete(e.Text);
    }
}