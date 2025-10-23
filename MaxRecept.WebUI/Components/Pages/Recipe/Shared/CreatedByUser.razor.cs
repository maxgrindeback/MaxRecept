using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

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
    private static string GetInitials(string? name)
    {
        // TODO lägg på gemensamt ställe eftersom detta används på 2 ställen
        if (string.IsNullOrWhiteSpace(name))
            return "?";

        // pick first two non-space letters/digits
        var chars = name
            .Where(ch => char.IsLetterOrDigit(ch))
            .Take(2)
            .ToArray();

        if (chars.Length == 0) return "?";
        return new string(chars);
    }
}
