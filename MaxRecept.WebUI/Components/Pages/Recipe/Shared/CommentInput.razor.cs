using MaxRecept.Application.Services;
using MaxRecept.Application.Services.Interfaces;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Serilog;

namespace MaxRecept.WebUI.Components.Pages.Recipe.Shared;

public partial class CommentInput : ComponentBase
{
    [Inject] public required ICommentService CommentService { get; set; }
    [Inject] public required IHttpContextAccessor HttpContextAccessor { get; set; }
    [Inject] public required IIdentityService IdentityService { get; set; }
    [Inject] public required ISnackbar Snackbar { get; set; }


    [Parameter] public required int RecipeId { get; set; }
    [Parameter] public int? ParentId { get; set; } = null;
    [Parameter] public EventCallback OnCommentAdded { get; set; }
    [Parameter] public bool Visible { get; set; } = true;

    private string _commentText = "";
    private string _commentName = "";
    private bool _commentAnonymous = false;
    private string? _userId;
    private string? _userName;
    private const string AnonymousLabel = "Anonym";

    private bool CommentAnonymous
    {
        get => _commentAnonymous; 
        set
        {
            _commentAnonymous = value;
            _commentName = value ? AnonymousLabel : _userName ?? "";
        }
    }

    protected bool IsSubmitDisabled => string.IsNullOrWhiteSpace(_commentText) || string.IsNullOrWhiteSpace(_commentName);

    protected override async Task OnInitializedAsync()
    {
        _userName = await IdentityService.GetUserNameAsync();
        _userId = await IdentityService.GetUserIdAsync();
        _commentName = _userName ?? "";
    }

    protected async Task SubmitComment()
    {
        if (IsSubmitDisabled)
        {
            Snackbar.Add("Fyll i både namn och kommentar", Severity.Error);
            return;
        }

        var newComment = new CommentDto
        {
            DisplayName = _commentName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IpAddress = HttpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            ParentId = ParentId,
            Text = _commentText.Trim(),
            User = _userId == null ? null : new CommentUserDto { Id = _userId }
        };

        try
        {
            await CommentService.AddCommentToRecipe(newComment, RecipeId);
            Snackbar.Add("Tack för din kommentar!", Severity.Success);

            _commentText = "";

            if (OnCommentAdded.HasDelegate)
                await OnCommentAdded.InvokeAsync(null);
        }
        catch (Exception ex)
        {
            Snackbar.Add("Kunde inte spara kommentaren.", Severity.Error);
            Log.Error(ex, "Failed to save comment to recipe {RecipeId}", RecipeId);
        }
    }
}
