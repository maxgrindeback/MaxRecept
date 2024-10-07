namespace MaxRecept.WebUI.Components.Layout;

using MaxRecept.Application.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
//using Microsoft.FluentUI.AspNetCore.Components.DesignTokens;

public partial class NavBar : ComponentBase
{
    [Inject]
    public required IIdentityService IdentityService { get; set; }

    //[Inject]
    //private AccentStrokeControlActive AccentStrokeControlActive { get; set; } = default!;

    private bool isSignedIn;
    private FluentPersona? fluentPersona;

    protected override async Task OnInitializedAsync()
    {
        isSignedIn = await IdentityService.IsSignedInAsync();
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
}

