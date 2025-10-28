//using MaxRecept.Domain.DTOs;
//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Components.Web;
//using Microsoft.FluentUI.AspNetCore.Components;

//namespace MaxRecept.WebUI.Components.Shared;

//public partial class CustomAutocomplete<T> : ComponentBase
//{
//	[Parameter] public required T Item { get; set; }
//	[Parameter] public EventCallback<(T, int, string)> OnSelectItem { get; set; }
//	[Parameter] public IEnumerable<AutocompleteOptionDto> SelectedItems { get; set; } = [];
//	[Parameter] public required Func<OptionsSearchEventArgs<AutocompleteOptionDto>, Task> OnOptionsSearch { get; set; }
//	[Parameter] public IEnumerable<string>? Placeholders { get; set; }
//	[Parameter] public string? InitialSelectedLabel { get; set; }
//	[Parameter] public int? InitialSelectedId { get; set; }
//	[Parameter] public string? Width { get; set; }

//	private readonly Random _random = new();
//	private string GetPlaceholder()
//	{
//		if (Placeholders != null && Placeholders.Any())
//		{
//			int index = _random.Next(Placeholders.Count());
//			return Placeholders.ElementAt(index);
//		}
//		return "";
//	}

//	private void OnValueChanged(IEnumerable<AutocompleteOptionDto> selectedOptions)
//	{
//		SelectedItems = selectedOptions;
//		var id = 0;
//		var label = "";
//		if (selectedOptions.Any()){
//			id = int.Parse(selectedOptions.First().Id);
//			label = selectedOptions.First().Label;
//		}
//		var args = (Item, id, label);
//		OnSelectItem.InvokeAsync(args);
//	}

//	protected override void OnInitialized()
//	{
//		if (!string.IsNullOrEmpty(InitialSelectedLabel) && InitialSelectedId != null /*&& InitialSelectedId > 0 funkar inte med negativ testdata*/)
//		{
//			SelectedItems = new List<AutocompleteOptionDto>
//			{
//				new AutocompleteOptionDto(InitialSelectedId.ToString()!, InitialSelectedLabel, null)
//			};
//		}
//	}

//    private async Task HandleSearchWithPostProcessing(OptionsSearchEventArgs<AutocompleteOptionDto> e)
//    {
//        if (OnOptionsSearch is not null)
//            await OnOptionsSearch.Invoke(e);

//        if (e.Items != null)
//            e.Items = CustomAutocomplete<T>.AddGroupHeaders(e.Items);
//    }

//    private static IEnumerable<AutocompleteOptionDto> AddGroupHeaders(IEnumerable<AutocompleteOptionDto> items)
//    {
//		// Add category headers if any exist
//		// Checking only the first one and assuming all or none have categories
//        if (items.FirstOrDefault()?.Category != null)
//        {
//            return items
//                .GroupBy(item => item.Category)
//                .SelectMany(group =>
//                {
//                    var header = new AutocompleteOptionDto("", "", group.Key) { IsGroupHeader = true };
//                    return new[] { header }.Concat(group);
//                });
//        }

//        return items;
//    }
//}

////Workaround for https://github.com/dotnet/razor/issues/9683
//class RenderModeInteractiveServer : RenderModeAttribute
//{
//	public override IComponentRenderMode Mode => RenderMode.InteractiveServer;
//}