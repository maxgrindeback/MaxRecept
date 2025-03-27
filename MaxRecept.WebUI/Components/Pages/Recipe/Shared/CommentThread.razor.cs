using MaxRecept.Domain.Models;
using Microsoft.AspNetCore.Components;

public class CommentThreadBase : ComponentBase
{
    [Parameter] public required Comment Comment { get; set; }
    [Parameter] public int IndentLevel { get; set; } = 0;

    protected string Margin => $"margin-left: {IndentLevel * 40}px;";
}
