using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CustomAutocomplete : ComponentBase
{
	private List<AutocompleteOption> _selectedItems = new List<AutocompleteOption>();

	[Parameter]
	public AutocompleteOption SelectedItem
	{
		get => _selectedItems.FirstOrDefault();
		set
		{
			if (_selectedItems.FirstOrDefault() != value && value != null)
			{
					if (_selectedItems.Count == 0)
					{
						_selectedItems.Add(value);
					}
					else
					{
						_selectedItems[0] = value;
					}

					SelectedItemChanged.InvokeAsync(value);
					SelectedItemsChanged.InvokeAsync(_selectedItems);
				}
		}
	}

	[Parameter]
	public IEnumerable<AutocompleteOption> SelectedItems
	{
		get => _selectedItems;
		set
		{
			if (!Equals(_selectedItems, value))
			{
				_selectedItems = value?.ToList() ?? new List<AutocompleteOption>();
				SelectedItemsChanged.InvokeAsync(_selectedItems);
				SelectedItemChanged.InvokeAsync(_selectedItems.FirstOrDefault());
			}
		}
	}

	[Parameter]
	public EventCallback<AutocompleteOption> SelectedItemChanged { get; set; }

	[Parameter]
	public EventCallback<IEnumerable<AutocompleteOption>> SelectedItemsChanged { get; set; }

	private Random _random = new Random();
	[Parameter]
	public Func<OptionsSearchEventArgs<AutocompleteOption>, Task> OnOptionsSearch { get; set; }

	[Parameter] public IEnumerable<string> Placeholders { get; set; }

	private string GetPlaceholder()
	{
		if (Placeholders != null && Placeholders.Any())
		{
			int index = _random.Next(Placeholders.Count());
			return Placeholders.ElementAt(index);
		}

		return "";
	}
}
