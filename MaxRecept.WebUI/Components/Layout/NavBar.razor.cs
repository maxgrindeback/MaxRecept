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
    [Inject] HttpClient Http { get; set; } = default!;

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

    private async Task Logout()
    {
        var resp = await Http.PostAsync("/auth/logout", null);
        if (resp.IsSuccessStatusCode)
            NavigationManager.NavigateTo("/", forceLoad: true);
    }
}

