using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace MaxRecept.WebUI.Components.Pages;

public partial class Recipe : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService{ get; set; }

	[Parameter]
	public int Id { get; set; }

	public RecipeViewModel? Model { get; set; }

	protected override async Task OnInitializedAsync()
	{
		Model = await RecipeService.GetRecipeByIdAsync(Id);
	}
}
