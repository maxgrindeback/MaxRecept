using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class CommentSection : ComponentBase
{
    [Inject] public required ICommentService CommentService { get; set; }

    [Parameter] public required int RecipeId { get; set; }

    private IEnumerable<CommentDto>? Comments { get; set; }
    private int TotalCommentCount => Comments?.Sum(CountCommentsRecursive) ?? 0;

    protected override async Task OnInitializedAsync()
    {
        await FetchComments();
    }

    private async Task FetchComments()
    {
        Comments = await CommentService.GetCommentsAsync(RecipeId);
    }

    private async Task OnCommentAdded()
    {
        await FetchComments();
        StateHasChanged();
    }

    private int CountCommentsRecursive(CommentDto comment)
    {
        var hasReplies = comment.Replies != null && comment.Replies.Count != 0;

        // Skip this comment completely if deleted and has no replies
        if (comment.IsDeleted && !hasReplies)
            return 0;

        // Otherwise count this comment + all its valid replies recursively
        return 1 + comment.Replies?.Sum(CountCommentsRecursive) ?? 0;
    }
}
