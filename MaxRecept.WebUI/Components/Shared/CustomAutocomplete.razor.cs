using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CustomAutocomplete : ComponentBase
{
	//public IEnumerable<AutocompleteOption> SelectedItems { get; private set; } = Array.Empty<AutocompleteOption>();
	private Random _random = new Random();


	private AutocompleteOption _selectedItem;

	[Parameter]
	public AutocompleteOption SelectedItem
	{
		get => _selectedItem;
		set
		{
			if (_selectedItem != value)
			{
				_selectedItem = value;
				// Update the internal list for the autocomplete
				_selectedItems = _selectedItem != null ? new List<AutocompleteOption> { _selectedItem } : Array.Empty<AutocompleteOption>();
				SelectedItemsChanged.InvokeAsync(_selectedItems);
			}
		}
	}

	// This is still needed for the autocomplete to work with a list
	private IEnumerable<AutocompleteOption> _selectedItems = Array.Empty<AutocompleteOption>();

	// Autocomplete requires this to remain
	[Parameter]
	public IEnumerable<AutocompleteOption> SelectedItems
	{
		get => _selectedItems;
		set
		{
			if (_selectedItems != value)
			{
				_selectedItems = value ?? new List<AutocompleteOption>();
				// Ensure the single item is updated based on the first item in the list
				_selectedItem = _selectedItems.FirstOrDefault();
				SelectedItemsChanged.InvokeAsync(value);
			}
		}
	}

	[Parameter]
	public EventCallback<IEnumerable<AutocompleteOption>> SelectedItemsChanged { get; set; }


	//private IEnumerable<AutocompleteOption> _selectedItems = Array.Empty<AutocompleteOption>();

	//[Parameter]
	//public IEnumerable<AutocompleteOption> SelectedItems
	//{
	//	get => _selectedItems;
	//	set
	//	{
	//		if (_selectedItems != value)
	//		{
	//			_selectedItems = value ?? new List<AutocompleteOption>();
	//			SelectedItemsChanged.InvokeAsync(value);
	//		}
	//	}
	//}

	//[Parameter]
	//public EventCallback<IEnumerable<AutocompleteOption>> SelectedItemsChanged { get; set; }

	[Parameter]
	public Func<OptionsSearchEventArgs<AutocompleteOption>, Task> OnOptionsSearch { get; set; }

	[Parameter] public IEnumerable<string> Placeholders { get; set; }

	[Parameter]
	public string? InitialSelectedLabel { get; set; }

	[Parameter]
	public int? InitialSelectedId { get; set; }

	private string GetPlaceholder()
	{
		if (Placeholders != null && Placeholders.Any())
		{
			int index = _random.Next(Placeholders.Count());
			return Placeholders.ElementAt(index);
		}

		return "";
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
