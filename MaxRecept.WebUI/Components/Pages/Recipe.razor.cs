using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace MaxRecept.WebUI.Components.Pages;

public partial class Recipe : ComponentBase
{
    [Inject]
    public required IRecipeService RecipeService{ get; set; }

    [Inject]
    public required AuthenticationStateProvider AuthenticationStateProvider { get; set; }

    [Parameter]
	public int Id { get; set; }

	public RecipeViewModel? Model { get; set; }

    private bool isSignedIn;

    protected override async Task OnInitializedAsync()
	{
		Model = await RecipeService.GetRecipeByIdAsync(Id);
        isSignedIn = await IsSignedIn();
    }
	int SelectedValue = 0;
	int? HoverValue = null;

	private string LabelText => (HoverValue ?? SelectedValue) switch
	{
		1 => "Very bad",
		2 => "Bad",
		3 => "Sufficient",
		4 => "Good",
		5 => "Awesome!",
		_ => "Rate our product!"
	};

    private async Task<bool> IsSignedIn()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        return authState.User.Identity != null && authState.User.Identity.IsAuthenticated;
    }
}
