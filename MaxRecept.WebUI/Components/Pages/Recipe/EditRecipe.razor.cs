using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class EditRecipe : ComponentBase
{
    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IRecipeTagService RecipeTagService { get; set; }
    [Inject] public required IImageService ImageService { get; set; }
    [Inject] public required IUnitService UnitService { get; set; }
    [Inject] public required IIngredientService IngredientService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }

    [Parameter] public int? Id { get; set; }

    public EditRecipeDto? Recipe { get; set; }

    private int _tempIdCounter = -1; // TODO kanske inte ska använda detta?
    private int GetNextTempId() => _tempIdCounter--;

    private IEnumerable<AutocompleteOptionDto> SelectedRecipeTags
    {
        get => Recipe!.RecipeTags
            .Select(tag => new AutocompleteOptionDto(tag.Id.ToString(), tag.TagName ?? "", null))
            .ToList();

        set
        {
            Recipe!.RecipeTags = value
                .Select(opt => new RecipeTagDto { Id = int.Parse(opt.Id), TagName = opt.Label })
                .ToList();
        }
    }


    protected override async Task OnInitializedAsync()
    {
        if(Id == null)
        {
            // Default values for new recipe
            Recipe = new EditRecipeDto()
            {
                Id = GetNextTempId(),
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
			var newRecipe = new ViewRecipeDto // TODO EditRecipeDto?
			{
                Instructions = new List<InstructionDto> { new InstructionDto { Id = GetNextTempId() } }
			};

			var newIngredientAsIngredient = new RecipeAsIngredientDto
			{
                Id = GetNextTempId(),
                Unit = newUnit,
				UsedRecipe = newRecipe
			};
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
		}
        else
        {
			var newIngredientAsIngredient = new IngredientAsIngredientDto
            {
                Id = GetNextTempId(),
                Unit = newUnit,
                Ingredient = new IngredientDto { Id = GetNextTempId() }
            };
            ingredientSet.RecipeIngredients.Add(newIngredientAsIngredient);
        }
    }
    
    private void AddStep(InstructionDto instruction)
    {
        instruction.Steps.Add(new StepDto()
        {
            Id = GetNextTempId(),
			StepNumber = instruction.Steps.Count() + 1
		});
    }

    private void RemoveIngredient(RecipeIngredientSetDto set, RecipeIngredientDto ingredient)
    {
        set.RecipeIngredients.Remove(ingredient);
        StateHasChanged();
    }

    private void AddInstruction()
    {
        Recipe!.Instructions.Add(new InstructionDto()
        {
            Id = GetNextTempId(),
            Steps = [new StepDto { StepNumber = 1}]
        });
    }
    private void AddIngredientSet()
    {
        Recipe!.RecipeIngredientSets.Add(new RecipeIngredientSetDto { Id = GetNextTempId(), RecipeIngredients = [new IngredientAsIngredientDto { Id = GetNextTempId() } ] });
    }
    private void AddImage()
    {
        Recipe!.Images.Add(new ImageDto { Id = GetNextTempId() });
    }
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
	private async Task OnSelectUnitAsync((RecipeIngredientDto unit, int id, string label) args)
    {
		args.unit.Unit = args.id > 0 ? await UnitService.GetUnitByIdAsync(args.id) : null;
		StateHasChanged();
	}
	private async Task OnSelectIngredientAsync((RecipeIngredientDto ingredient, int id, string label) args)
	{
		if (args.ingredient is RecipeAsIngredientDto recipeAsIngredient)
        {
			recipeAsIngredient.UsedRecipe = new ViewRecipeDto() { Id = args.id, Name = args.label, Instructions = [new()] };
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

    private async Task OnImageSelected(IEnumerable<FluentInputFileEventArgs> files, ImageDto image)
    {
        var file = files.FirstOrDefault();
        if (file?.Stream == null)
            return;

        await using var stream = file.Stream;

        var blobFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.Name);

        var url = await ImageService.UploadImageAsync(blobFileName, stream);

        image.Url = url;
        image.FileName = file.Name;

        StateHasChanged();
    }
}