using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.FluentUI.AspNetCore.Components;
using System.Collections.Generic;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CustomAutocomplete<T> : ComponentBase
{
	[Parameter] public required T Item { get; set; }
	[Parameter] public EventCallback<(T, int, string)> OnSelectItem { get; set; }
	[Parameter] public IEnumerable<AutocompleteOption> SelectedItems { get; set; } = [];
	[Parameter] public required Func<OptionsSearchEventArgs<AutocompleteOption>, Task> OnOptionsSearch { get; set; }
	[Parameter] public IEnumerable<string>? Placeholders { get; set; }
	[Parameter] public string? InitialSelectedLabel { get; set; }
	[Parameter] public int? InitialSelectedId { get; set; }

	private readonly Random _random = new();
	private string GetPlaceholder()
	{
		if (Placeholders != null && Placeholders.Any())
		{
			int index = _random.Next(Placeholders.Count());
			return Placeholders.ElementAt(index);
		}
		return "";
	}

	private void OnValueChanged(IEnumerable<AutocompleteOption> selectedOptions)
	{
		SelectedItems = selectedOptions;
		var id = 0;
		var label = "";
		if (selectedOptions.Any()){
			id = int.Parse(selectedOptions.First().Id);
			label = selectedOptions.First().Label;
		}
		var args = (Item, id, label);
		OnSelectItem.InvokeAsync(args);
	}

	protected override void OnInitialized()
	{
		if (!string.IsNullOrEmpty(InitialSelectedLabel) && InitialSelectedId != null /*&& InitialSelectedId > 0 funkar inte med negativ testdata*/)
		{
			SelectedItems = new List<AutocompleteOption>
			{
				new AutocompleteOption(InitialSelectedId.ToString()!, InitialSelectedLabel)
			};
		}
	}
}

//Workaround for https://github.com/dotnet/razor/issues/9683
class RenderModeInteractiveServer : RenderModeAttribute
{
	public override IComponentRenderMode Mode => RenderMode.InteractiveServer;
}