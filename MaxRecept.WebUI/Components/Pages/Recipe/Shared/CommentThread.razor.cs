using BlazorPro.BlazorSize;
using MaxRecept.Domain.DTOs;
using MaxRecept.WebUI.Components.Shared;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;
public partial class CommentThread : ComponentBase
{
    [Parameter] public required CommentDto Comment { get; set; }
    [Parameter] public required int RecipeId { get; set; }
    [Parameter] public int IndentLevel { get; set; } = 0;
    [Parameter] public EventCallback OnAnyCommentAdded { get; set; }
    [Parameter] public string? ReplyTo { get; set; }
    [Inject] public required IResizeListener ResizeListener { get; set; }
    [Inject] public required NavigationManager NavigationManager { get; set; }

    private bool RepliesAreVisible { get; set; } = true;
    protected bool ShowReplyInput { get; set; } = false;
    private int indentPixels = 30;
    private int maxIndentLevel = 10;
    private bool IsAnonymous => !Comment.IsDeleted && (string.IsNullOrEmpty(Comment.DisplayName) || Comment.DisplayName.Equals("Anonym", StringComparison.CurrentCultureIgnoreCase));
    protected string Padding => IndentLevel > 0 && IndentLevel <= maxIndentLevel
        ? $"padding-left: {indentPixels}px; border-left: 1px solid var(--mud-palette-gray-light);"
        : "";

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

    private void OnUserCardClick()
    {
        NavigationManager.NavigateTo($"/User/{Comment?.User?.Id}");
    }

    private async void WindowResized(object? sender, BrowserWindowSize window)
    {
        await SetStyleForWidth(window.Width);
        StateHasChanged();
    }

    private Task SetStyleForWidth(int width)
    {
        indentPixels = width < 575 ? 15 : 30;
        maxIndentLevel = width < 575 ? 5 : 10;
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

    private void ToggleShowReplies()
    {
        RepliesAreVisible = !RepliesAreVisible;
    }

    protected async Task HandleReplyAdded()
    {
        ShowReplyInput = false;
        if (OnAnyCommentAdded.HasDelegate)
            await OnAnyCommentAdded.InvokeAsync(null);
    }

    private static string GetInitials(string? name)
    {
        // TODO lägg på gemensamt ställe eftersom detta används på 2 ställen
        if (string.IsNullOrWhiteSpace(name))
            return "?";

        // pick first two non-space letters/digits
        var chars = name
            .Where(ch => char.IsLetterOrDigit(ch))
            .Take(2)
            .ToArray();

        if (chars.Length == 0) return "?";
        return new string(chars);
    }
}
