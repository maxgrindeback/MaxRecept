namespace MaxRecept.WebUI.Components.Layout;

using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.FluentUI.AspNetCore.Components;

//using Microsoft.FluentUI.AspNetCore.Components.DesignTokens;

public partial class NavBar : ComponentBase, IDisposable
{
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }
    [Inject] public required IUserService UserService { get; set; }

    //[Inject]
    //private AccentStrokeControlActive AccentStrokeControlActive { get; set; } = default!;

    private Dictionary<DesignThemeModes, string> themeModeNames = new()
    {
        { DesignThemeModes.System, "Systemets tema" },
        { DesignThemeModes.Light, "Ljust läge" },
        { DesignThemeModes.Dark, "Mörkt läge" }
    };
    public DesignThemeModes Mode { get; set; }
    public OfficeColor? OfficeColor { get; set; }

    private string _query = string.Empty;
    private bool _isSignedIn;
    private FluentPersona? _fluentPersona;
    private ApplicationUserDto? _user;

    protected override async Task OnInitializedAsync()
    {
        _user = await UserService.GetCurrentUserAsync();
        _isSignedIn = await IdentityService.IsSignedInAsync();
        NavigationManager.LocationChanged += OnLocationChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        // Make sure query is cleared after search
        _query = string.Empty;
        StateHasChanged();
    }

    public void Dispose()
    {
        NavigationManager.LocationChanged -= OnLocationChanged;
    }
    
    public void OnThemeChanged()
    {
        // Refreshing the page to force theme of entire app to change
        NavigationManager.NavigateTo(NavigationManager.Uri, true);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        //if (firstRender)
        //{
        //    await AccentStrokeControlActive.WithDefault("#000000".ToSwatch());
        //    await AccentStrokeControlActive.SetValueFor(fluentPersona!.Element, "#000000".ToSwatch());
        //    StateHasChanged();
        //}

        //TODO se om man kan sätta bakgrundsfärg på persona, ovan verkar inte fungera
    }

    private void OnSearchKeyPress(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            HandleSearchInput();
    }
    private void HandleSearchInput()
    {
        if (_query.Length > 0)
            NavigationManager.NavigateTo($"/Search?q={_query}");
    }
}

