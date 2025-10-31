using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MaxRecept.WebUI.Components.Shared;
public partial class CustomAvatar : ComponentBase
{
    [Parameter] public string? Url { get; set; }
    [Parameter] public string? UserName { get; set; }
    [Parameter] public Size? Size { get; set; }

    private static string GetInitials(string? name)
    {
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