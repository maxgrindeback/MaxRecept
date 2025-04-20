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
    [Parameter] public string? Width { get; set; }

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

        var common = $"height:fit-content; background-color:var(--neutral-layer-1); border: 1px solid var(--neutral-stroke-rest); width: {Width ?? "100%"};";

        _baseStyle = Type switch
        {
            CustomCardType.Outer => $"{common} padding:{paddingOuter}; margin-bottom:15px; box-shadow: 0 1px 2px rgba(0, 0, 0, 0.04); border-radius:6px;",
            CustomCardType.Inner => $"{common} padding:{paddingInner}; margin-bottom:10px; box-shadow: none; border-radius:4px;",
            _ => "height:fit-content;"
        };

         _hoverStyle = "cursor: pointer; transform: scale(1.01); border-color: var(--accent-stroke-control-hover); box-shadow: 0 4px 10px rgba(0,0,0,0.06); transition: transform 0.15s ease, border-color 0.15s ease, box-shadow 0.15s ease;";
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