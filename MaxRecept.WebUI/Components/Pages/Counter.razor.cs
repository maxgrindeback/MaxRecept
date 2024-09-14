using MediatR;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages;

public partial class Counter : ComponentBase
{
    [Inject]
    public required IMediator Mediator { get; set; }

    private int currentCount = 0;

    private void IncrementCount()
    {
        currentCount++;
    }
}
