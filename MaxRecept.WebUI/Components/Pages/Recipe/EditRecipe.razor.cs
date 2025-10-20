using Blazored.FluentValidation;
using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Pages.Admin;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.FluentUI.AspNetCore.Components;
using System;
using System.Linq;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class EditRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IRecipeTagService RecipeTagService { get; set; }
    [Inject] public required IImageService ImageService { get; set; }
    [Inject] public required IUnitService UnitService { get; set; }
    [Inject] public required IIngredientService IngredientService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }

    [Parameter] public int? Id { get; set; }

    public RecipeDto? Recipe { get; set; }

    private IEnumerable<AutocompleteOptionDto> SelectedRecipeTags
    {
        get => Recipe!.RecipeTags
            .Select(tag => new AutocompleteOptionDto(
                tag.Id.ToString(),
                tag.TagName ?? "",
                null))
            .ToList();

        set
        {
            var incoming = (value ?? Enumerable.Empty<AutocompleteOptionDto>()).ToList();

            var distinct = incoming
                .Where(i => !i.IsGroupHeader)
                .DistinctBy(i => i.Id)
                .ToList();

            Recipe!.RecipeTags = distinct
                .Select(opt => new RecipeTagDto
                {
                    Id = int.Parse(opt.Id),
                    TagName = opt.Label
                })
                .ToList();
        }
    }
    private EditContext? _editContext;
    private FluentValidationValidator? _fluentValidator;

    protected override async Task OnInitializedAsync()
    {
        if(Id == null)
        {
            // Default values for new recipe
            Recipe = new RecipeDto()
            {
                Instructions = [new InstructionDto { Steps = [new StepDto { StepNumber = 1 }] }],
                RecipeIngredientSets = [new()]            
            };
            AddIngredient(Recipe.RecipeIngredientSets.First(), false);
        }
        else
        {
            Recipe = await RecipeService.GetEditRecipeByIdAsync(Id.Value);
        }

        // Validate on field change. Needed to validate nested components
        _editContext = new EditContext(Recipe);
        _editContext.OnFieldChanged += (s, e) =>
        {
            _fluentValidator?.Validate();
        };
    }

    private async Task OnValidSubmitAsync()
    {
        //TODO ladda om sidan?
        if (Id > 0)
        {
            await RecipeService.UpdateRecipeAsync(Recipe!);
            ToastService.ShowToast(
                ToastIntent.Success,
                "Receptet har uppdaterats",
                3000
            );
        }
        else
        {
            await RecipeService.AddRecipeAsync(Recipe!);
            ToastService.ShowToast(
                ToastIntent.Success,
                "Receptet har skapats",
                3000
            );
        }
    }

    // Ingredients
    private void AddIngredient(RecipeIngredientSetDto ingredientSet, bool isRecipe = false)
    {
        var newUnit = new UnitDto();
        if (isRecipe)
        {
			var newRecipe = new RecipeDto
			{
                Instructions = [new InstructionDto()]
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
        SortIngredients(ingredientSet);
    }
    private void RemoveIngredient(RecipeIngredientSetDto ingredientSet, RecipeIngredientDto ingredient)
    {
        ingredientSet.RecipeIngredients.Remove(ingredient);
        SortIngredients(ingredientSet);
    }
    private void MoveIngredientDown(RecipeIngredientSetDto ingredientSet, RecipeIngredientDto ingredient)
    {
        var index = ingredientSet.RecipeIngredients.IndexOf(ingredient);

        if (index < ingredientSet.RecipeIngredients.Count - 1)
        {
            // Swap with next
            (ingredientSet.RecipeIngredients[index + 1], ingredientSet.RecipeIngredients[index]) = (ingredientSet.RecipeIngredients[index], ingredientSet.RecipeIngredients[index + 1]);
            SortIngredients(ingredientSet);
        }
    }
    private void MoveIngredientUp(RecipeIngredientSetDto ingredientSet, RecipeIngredientDto ingredient)
    {
        var index = ingredientSet.RecipeIngredients.IndexOf(ingredient);

        if (index > 0)
        {
            // Swap with previous
            (ingredientSet.RecipeIngredients[index - 1], ingredientSet.RecipeIngredients[index]) = (ingredientSet.RecipeIngredients[index], ingredientSet.RecipeIngredients[index - 1]);
            SortIngredients(ingredientSet);
        }
    }

    private void SortIngredients(RecipeIngredientSetDto ingredientSet)
    {
        for (int i = 0; i < ingredientSet.RecipeIngredients.Count; i++)
        {
            ingredientSet.RecipeIngredients[i].SortOrder = i;
        }

        StateHasChanged();
    }

    // Steps
    private void AddStep(InstructionDto instruction)
    {
        instruction.Steps.Add(new StepDto());
        CalculateStepNumbers(instruction);
    }

    private void RemoveStep(InstructionDto instruction, StepDto step)
    {
        instruction.Steps.Remove(step);
        CalculateStepNumbers(instruction);
    }
    private void MoveStepDown(InstructionDto instruction, StepDto step)
    {
        var index = instruction.Steps.IndexOf(step);

        if (index < instruction.Steps.Count - 1)
        {
            // Swap with next
            (instruction.Steps[index + 1], instruction.Steps[index]) = (instruction.Steps[index], instruction.Steps[index + 1]);
            CalculateStepNumbers(instruction);
        }
    }
    private void MoveStepUp(InstructionDto instruction, StepDto step)
    {
        var index = instruction.Steps.IndexOf(step);

        if (index > 0)
        {
            // Swap with previous
            (instruction.Steps[index - 1], instruction.Steps[index]) = (instruction.Steps[index], instruction.Steps[index - 1]);
            CalculateStepNumbers(instruction);
        }
    }
    private void CalculateStepNumbers(InstructionDto instruction)
    {
        for (int i = 0; i < instruction.Steps.Count; i++)
        {
            instruction.Steps[i].StepNumber = i + 1;
        }
        StateHasChanged();
    }

    // Instructions
    private void AddInstruction()
    {
        Recipe!.Instructions.Add(new InstructionDto()
        {
            Steps = [new StepDto { StepNumber = 1}]
        });
    }

    private void RemoveInstruction(InstructionDto instruction)
    {
        Recipe!.Instructions.Remove(instruction);
        StateHasChanged();
    }

    // IngredientSets
    private void AddIngredientSet()
    {
        Recipe!.RecipeIngredientSets.Add(new RecipeIngredientSetDto { RecipeIngredients = [new IngredientAsIngredientDto() ] });
    }

    private void RemoveIngredientSet(RecipeIngredientSetDto set)
    {
        Recipe!.RecipeIngredientSets.Remove(set);
        StateHasChanged();
    }

    // Images
    private void AddImage()
    {
        Recipe!.Images.Add(new ImageDto());
        SortImages();
    }

    private void RemoveImage(ImageDto image)
    {
        Recipe!.Images.Remove(image);
        SortImages();
    }
    private void MoveImageDown(ImageDto image)
    {
        var index = Recipe!.Images.IndexOf(image);

        if (index < Recipe!.Images.Count - 1)
        {
            // Swap with next
            (Recipe!.Images[index + 1], Recipe!.Images[index]) = (Recipe!.Images[index], Recipe!.Images[index + 1]);
            SortImages();
        }
    }
    private void MoveImageUp(ImageDto image)
    {
        var index = Recipe!.Images.IndexOf(image);

        if (index > 0)
        {
            // Swap with previous
            (Recipe!.Images[index - 1], Recipe!.Images[index]) = (Recipe!.Images[index], Recipe!.Images[index - 1]);
            SortImages();
        }
    }
    private void SortImages()
    {
        for (int i = 0; i < Recipe!.Images.Count; i++)
        {
            Recipe.Images[i].SortOrder = i;
        }

        StateHasChanged();
    }

    // OnSearch
    private async Task OnIngredientSearchAsync(OptionsSearchEventArgs<AutocompleteOptionDto> e)
    {
        if (e.Text.Length < 1)
        {
            e.Items = null;
            return;
        }

        e.Items = await IngredientService.IngredientAutocomplete(e.Text);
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
        e.Items = await UnitService.UnitAutocomplete(e.Text);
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

    // OnSelect
	private async Task OnSelectUnitAsync((RecipeIngredientDto unit, int id, string label) args)
    {
		args.unit.Unit = args.id > 0 ? await UnitService.GetUnitByIdAsync(args.id) : null;
		StateHasChanged();
	}
	private async Task OnSelectIngredientAsync((RecipeIngredientDto ingredient, int id, string label) args)
	{
		if (args.ingredient is RecipeAsIngredientDto recipeAsIngredient)
        {
			recipeAsIngredient.UsedRecipe = new RecipeDto() { Id = args.id, Name = args.label, Instructions = [new()] };
			//TODO kolla att det är positivt när inga negativa värden finns i testdatan
		}
		else if (args.ingredient is IngredientAsIngredientDto ingredientAsIngredient)
        {
			ingredientAsIngredient.Ingredient = args.id != 0 ? await IngredientService.GetIngredientByIdAsync(args.id) : null;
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
        e.Items = await RecipeTagService.RecipeTagAutocomplete(e.Text);
    }

    private void HandleImageUpload((string originalFileName, string blobFileName, string url) result, ImageDto image)
    {
        image.Url = result.url;
        image.FileName = result.originalFileName;
    }
    
    private void HandleStepImageUpload((string originalFileName, string blobFileName, string url) result, StepDto step)
    {
        step.ImageUrl = result.url;
    }

    private void RemoveStepImage(StepDto step)
    {
        step.ImageUrl = ""; // TODO ta bort från blobstorage?
        StateHasChanged();
    }

    // TODO kolla om man kan göra bättre
    private static string IngredientDisplayName(RecipeIngredientDto x) => x switch
    {
        IngredientAsIngredientDto i => i.Ingredient != null ? i.Ingredient.Name ?? "" : "",
        RecipeAsIngredientDto r => r.UsedRecipe != null ? r.UsedRecipe.Name ?? "" : "",
        _ => ""
    };
}