using BlazorPro.BlazorSize;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

namespace MaxRecept.WebUI.Components.Shared;

public enum CustomCardType
{
    Outer,
    Inner
}

public partial class CustomCard : ComponentBase
{
    [Inject] public required ITooltipService TooltipService { get; set; }
    [Inject] public required IResizeListener ResizeListener { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public CustomCardType Type { get; set; } = CustomCardType.Outer;
    [Parameter] public EventCallback OnClick { get; set; }
    [Parameter] public string? HeaderText { get; set; }
    [Parameter] public string? InfoText { get; set; }

    /// <summary>
    /// Custom content shown in the top of the card. If a title is provided then this content will be aligned to the right with the title on the left.
    /// </summary>
    [Parameter] public RenderFragment? CustomHeaderContent { get; set; }

    private readonly Guid guid = Guid.NewGuid();
    private string _baseStyle = string.Empty;
    private string _hoverStyle = string.Empty;
    private string _currentStyle = string.Empty;
    private string CardStyle => _currentStyle;

    protected async override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            ResizeListener.OnResized += WindowResized;
            var browserSize = await ResizeListener.GetBrowserWindowSize();
            await SetStyleForWidth(browserSize.Width);
            StateHasChanged();
        }
    }

    private async void WindowResized(object? sender, BrowserWindowSize window)
    {
        await SetStyleForWidth(window.Width);
        StateHasChanged();
    }

    private Task SetStyleForWidth(int width)
    {
        var paddingOuter = width < 575 ? "15px" : "20px";
        var paddingInner = width < 575 ? "10px" : "15px";

        var common = "height:fit-content; border-radius:6px; background-color:var(--neutral-layer-1); border: 1px solid var(--neutral-stroke-rest);";
        //var common = "height:fit-content; border-radius:6px; background-color:#fdfdfd; border:1px solid #e0e0e0;";
        //var common = "height:fit-content; border-radius:6px; background-color: #fdfdfd; border:1px solid rgba(0,0,0,0.05);";
        var commonInner = "height:fit-content; border-radius:4px; background-color:var(--neutral-layer-1); border: 1px solid var(--neutral-stroke-rest);";

        _baseStyle = Type switch
        {
            CustomCardType.Outer => $"{common} padding:{paddingOuter}; margin-bottom:15px; box-shadow: 0 1px 2px rgba(0, 0, 0, 0.04);",
            CustomCardType.Inner => $"{commonInner} padding:{paddingInner}; margin-bottom:10px; box-shadow: none;",
            //CustomCardType.Inner => $"{common} background-color:#fafbfc; padding:{paddingInner}; margin-bottom:10px; box-shadow: none;",
            // Om det ska vara annan bakgrundsfärg
            _ => "height:fit-content;"
        };

        //_hoverStyle = "cursor: pointer; transform: scale(1.02); box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); transition: transform 0.2s, box-shadow 0.2s;"; original
        //_hoverStyle = "cursor: pointer; transform: scale(1.01); box-shadow: 0 2px 4px rgba(0,0,0,0.08); transition: transform 0.2s, box-shadow 0.2s;"; chatgpt v1
        _hoverStyle = "cursor: pointer; box-shadow: 0 2px 6px rgba(0,0,0,0.06); transition: box-shadow 0.2s, border-color 0.2s;";

        _currentStyle = _baseStyle;

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        ResizeListener.OnResized -= WindowResized;
    }

    private void OnMouseOver()
    {
        if (OnClick.HasDelegate)
        {
            _currentStyle = $"{_baseStyle} {_hoverStyle}";
            StateHasChanged();
        }
    }

    private void OnMouseOut()
    {
        if (OnClick.HasDelegate)
        {
            _currentStyle = _baseStyle;
            StateHasChanged();
        }
    }
    private async Task HandleClick()
    {
        if (OnClick.HasDelegate)
        {
            await OnClick.InvokeAsync();
        }
    }
}