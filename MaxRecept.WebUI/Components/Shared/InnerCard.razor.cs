using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

namespace MaxRecept.WebUI.Components.Shared;

public partial class InnerCard : ComponentBase
{
    [Inject] public required ITooltipService TooltipService { get; set; }

    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public EventCallback OnClick { get; set; }

    private readonly Guid guid = Guid.NewGuid();

    private string _class = "";

    protected override void OnInitialized()
    {
        if (OnClick.HasDelegate)
        {
            _class = "card-inner-clickable";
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