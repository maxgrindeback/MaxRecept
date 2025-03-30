using MaxRecept.Domain.Models;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;
public partial class CommentThread : ComponentBase
{
    [Parameter] public required Comment Comment { get; set; }
    [Parameter] public required int RecipeId { get; set; }
    [Parameter] public int IndentLevel { get; set; } = 0;
    [Parameter] public EventCallback OnAnyCommentAdded { get; set; }

    protected bool ShowReplyInput { get; set; } = false;
    protected string Margin => $"margin-left: {IndentLevel * 40}px;";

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
