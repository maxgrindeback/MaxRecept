using BlazorPro.BlazorSize;
using MaxRecept.Domain.Models;
using MaxRecept.WebUI.Components.Shared;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;
public partial class CommentThread : ComponentBase
{
    [Parameter] public required Comment Comment { get; set; }
    [Parameter] public required int RecipeId { get; set; }
    [Parameter] public int IndentLevel { get; set; } = 0;
    [Parameter] public EventCallback OnAnyCommentAdded { get; set; }
    [Parameter] public string? ReplyTo { get; set; }
    [Inject] public required IResizeListener ResizeListener { get; set; }

    protected bool ShowReplyInput { get; set; } = false;
    private int indentPixels = 40;
    private int maxIndentLevel = 6;
    protected string Margin => IndentLevel <= maxIndentLevel
        ? $"margin-left: {IndentLevel * indentPixels}px;"
        : $"margin-left: {maxIndentLevel * indentPixels}px;";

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
        indentPixels = width < 575 ? 20 : 40;
        maxIndentLevel = width < 575 ? 3 : 6;
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        ResizeListener.OnResized -= WindowResized;
    }

    protected void ToggleReplyInput()
    {
        ShowReplyInput = !ShowReplyInput;
    }

    protected async Task HandleReplyAdded()
    {
        ShowReplyInput = false;
        if (OnAnyCommentAdded.HasDelegate)
            await OnAnyCommentAdded.InvokeAsync(null);
    }
}
