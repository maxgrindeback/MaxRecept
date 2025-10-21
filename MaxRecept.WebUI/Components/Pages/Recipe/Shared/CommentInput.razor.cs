using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using Serilog;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Application.Services;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class CommentInput : ComponentBase
{
    [Inject] public required ICommentService CommentService { get; set; }
    [Inject] public required IToastService ToastService { get; set; }
    [Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }

    [Parameter] public required int RecipeId { get; set; }
    [Parameter] public int? ParentId { get; set; } = null;
    [Parameter] public EventCallback OnCommentAdded { get; set; }
    [Parameter] public bool Visible { get; set; } = true;

    protected string commentText = "";
    public string commentName = "";
    protected bool commentAnonymous = false;
    protected string? userId;

    protected bool CommentAnonymous
    {
        get => commentAnonymous;
        set
        {
            commentAnonymous = value;
            commentName = value ? "Anonym" : string.IsNullOrEmpty(commentName) ||commentName == "Anonym" ? "" : commentName;
        }
    }

    protected bool IsSubmitDisabled => string.IsNullOrWhiteSpace(commentText) || string.IsNullOrWhiteSpace(commentName);

    protected override async Task OnInitializedAsync()
    {
        var userName = await IdentityService.GetUserNameAsync();
        userId = await IdentityService.GetUserIdAsync();
        commentName = userName ?? "";
    }

    protected async Task SubmitComment()
    {
        if (IsSubmitDisabled)
        {
            ToastService.ShowToast(ToastIntent.Error, "Fyll i både namn och kommentar", 3000);
            return;
        }

        var newComment = new CommentDto
        {
            DisplayName = commentAnonymous ? "Anonym" : commentName,
            CreatedAtUtc = DateTime.UtcNow,
            IpAddress = HttpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            ParentId = ParentId,
            Text = commentText,
            User = userId == null ? null : new CommentUserDto { Id = userId }
        };

        try
        {
            CommentService.AddCommentToRecipe(newComment, RecipeId);
            ToastService.ShowToast(ToastIntent.Success, "Tack för din kommentar!", 3000);
            commentText = "";

            if (OnCommentAdded.HasDelegate)
                await OnCommentAdded.InvokeAsync(null);
        }
        catch (Exception ex)
        {
            ToastService.ShowToast(ToastIntent.Error, "Kunde inte spara kommentaren.", 4000);
            Log.Error(ex, "Failed to save comment to recipe {RecipeId}", RecipeId);
        }
    }
}
