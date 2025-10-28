namespace MaxRecept.WebUI.Components.Layout;

using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

public partial class NavBar : ComponentBase
{
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Inject] public required IUserService UserService { get; set; }

    private MudTextField<string>? _search;
    private string _query = string.Empty;
    private ApplicationUserDto? _user;

    protected override async Task OnInitializedAsync()
    {
        _user = await UserService.GetCurrentUserAsync();
    }

    private async Task OnSearchKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            await HandleSearch();
    }
    private async Task HandleSearch()
    {
        if (string.IsNullOrWhiteSpace(_query)) return;

        NavigationManager.NavigateTo($"/Search?q={Uri.EscapeDataString(_query)}");

        // Clear input
        _query = string.Empty;
        await _search!.BlurAsync();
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

