using MaxRecept.Application.Services;
using MaxRecept.Application.ViewModels;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe;

public partial class Recipe : ComponentBase
{

    [Inject] public required IRecipeService RecipeService { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }

    [Parameter] public int Id { get; set; }

    public RecipeViewModel? Model { get; set; }

    private bool hasLikedRecipe;
    private bool mouseOverLike;
    private int selectedValue = 0;
    string? userId;

    protected override async Task OnInitializedAsync()
    {
        Model = await RecipeService.GetRecipeByIdAsync(Id);
        userId = await IdentityService.GetUserIdAsync();
        if (userId != null)
        {
            hasLikedRecipe = await RecipeService.HasLikedRecipe(Id, userId);
        }
    }

    private void OnMouseOverLike()
    {
        mouseOverLike = true;
    }

    private void OnMouseLeavingLike()
    {
        mouseOverLike = false;
    }
    private async void ToggleLike()
    {
        if (userId != null)
        {
            if (hasLikedRecipe)
            {
                RecipeService.RemoveLikeFromRecipe(Id, userId);
                hasLikedRecipe = false;
            }
            else
            {
                RecipeService.LikeRecipe(Id, userId);
                hasLikedRecipe = true;
            }
        }
    }
}
