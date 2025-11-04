using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using MaxRecept.Infrastructure.Persistence.Entities.Identity;
using MaxRecept.WebUI.IdentityTest;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class CreatedByUser : ComponentBase
{
    [Inject] public required IUserService UserService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Parameter] public required int RecipeId { get; set; }
    private ApplicationUserDto? User { get; set; }

    protected override async Task OnInitializedAsync()
    {
        User = await UserService.GetCreatedByUserAsync(RecipeId);
    }
    private void OnUserCardClick()
    {
        if(User != null)
        {
            NavigationManager.NavigateTo($"/User/{User.Id}");
        }
    }
}