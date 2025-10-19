using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CategoryAutocomplete<T> : ComponentBase
{
    [Parameter] public required T Item { get; set; }

    // (item, id, label)
    [Parameter] public EventCallback<(T, int, string)> OnSelectItem { get; set; }

    // Caller supplies async search -> returns AutocompleteOptionDto list
    [Parameter] public required Func<string, CancellationToken, Task<IEnumerable<AutocompleteOptionDto>>> OnOptionsSearch { get; set; }

    [Parameter] public IEnumerable<string>? Placeholders { get; set; }
    [Parameter] public string? InitialSelectedLabel { get; set; }
    [Parameter] public int? InitialSelectedId { get; set; }
    [Parameter] public string? Width { get; set; }

    private readonly Random _rng = new();
    private AutocompleteOptionDto? _value;

    protected override void OnParametersSet()
    {
        // Initialize selection once when incoming initial values exist
        if (_value is null && !string.IsNullOrWhiteSpace(InitialSelectedLabel) && InitialSelectedId is int id)
            _value = new AutocompleteOptionDto(id.ToString(), InitialSelectedLabel!, null);
    }

    private string GetPlaceholder()
    {
        if (Placeholders is null) return string.Empty;
        var list = Placeholders as IList<string> ?? Placeholders.ToList();
        return list.Count == 0 ? string.Empty : list[_rng.Next(list.Count)];
    }

    private async Task<IEnumerable<AutocompleteOptionDto>> SearchAsync(string text, CancellationToken ct)
    {
        var items = await OnOptionsSearch(text ?? string.Empty, ct) ?? Enumerable.Empty<AutocompleteOptionDto>();
        return AddGroupHeaders(items);
    }

    // Same “fake header” trick you used before
    private static IEnumerable<AutocompleteOptionDto> AddGroupHeaders(IEnumerable<AutocompleteOptionDto> items)
    {
        var list = items?.ToList() ?? [];
        if (list.FirstOrDefault()?.Category is null) return list;

        return list
            .GroupBy(i => i.Category)
            .SelectMany(g =>
            {
                var header = new AutocompleteOptionDto("", "", g.Key) { IsGroupHeader = true };
                return new[] { header }.Concat(g);
            });
    }

    private async Task OnValueChanged(AutocompleteOptionDto? option)
    {
        // Ignore clicks on group headers or clears
        if (option is null || option.IsGroupHeader)
        {
            _value = null;
            await OnSelectItem.InvokeAsync((Item, 0, ""));
            return;
        }

        _value = option;

        var id = int.TryParse(option.Id, out var parsed) ? parsed : 0;
        await OnSelectItem.InvokeAsync((Item, id, option.Label ?? ""));
    }
}