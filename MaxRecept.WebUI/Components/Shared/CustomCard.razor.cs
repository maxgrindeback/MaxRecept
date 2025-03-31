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

    protected override void OnInitialized()
    {
        // Set base style based on the card type
        _baseStyle = Type switch
        {
            CustomCardType.Outer => "height:fit-content; padding: 20px; margin-bottom: 20px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.2);",
            CustomCardType.Inner => "height:fit-content; padding: 15px; margin-bottom: 10px; box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);",
            _ => "height:fit-content;"
        };

        // Define the hover style
        _hoverStyle = "cursor: pointer; transform: scale(1.02); box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); transition: transform 0.2s, box-shadow 0.2s;";

        _currentStyle = _baseStyle;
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