namespace MaxRecept.WebUI.Components.Layout;

using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MudBlazor;

public partial class NavBar : ComponentBase
{
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Inject] public required IUserService UserService { get; set; }
    [Inject] public required IJSRuntime JS { get; set; }
    private MudTextField<string>? _search;
    private string _query = string.Empty;
    private ApplicationUserDto? _user;
    private const string LoginBaseHref = "/Account/Login";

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

    private void Login()
    {
        var url = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
        var href = LoginBaseHref;

        if (!string.IsNullOrEmpty(url) && !url.StartsWith(LoginBaseHref.TrimStart('/'), StringComparison.OrdinalIgnoreCase))
            href += $"?ReturnUrl={Uri.EscapeDataString("/" + url)}";

        NavigationManager.NavigateTo(href);
    }

    private async Task Logout()
    {
        var auth = await JS.InvokeAsync<IJSObjectReference>("import", "/js/auth.js");
        await auth.InvokeVoidAsync("logout");
        NavigationManager.NavigateTo("/", forceLoad: true);
    }
}

