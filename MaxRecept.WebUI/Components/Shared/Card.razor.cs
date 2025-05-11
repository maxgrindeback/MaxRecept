using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

namespace MaxRecept.WebUI.Components.Shared;

public partial class Card : ComponentBase
{
    [Inject] public required ITooltipService TooltipService { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback OnClick { get; set; }
    [Parameter] public string? HeaderText { get; set; }
    [Parameter] public string? InfoText { get; set; }

    /// <summary>
    /// Custom content shown in the top of the card. If a title is provided then this content will be aligned to the right with the title on the left.
    /// </summary>
    [Parameter] public RenderFragment? CustomHeaderContent { get; set; }

    private readonly Guid guid = Guid.NewGuid();
}