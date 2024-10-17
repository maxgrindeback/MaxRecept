using MaxRecept.Application.ViewModels;
using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CustomAutocomplete<T> : ComponentBase
{
	[Parameter] public T Item { get; set; }
	[Parameter] public EventCallback<(T, string)> OnSelectItem { get; set; }

	private List<AutocompleteOption> _selectedItems = new List<AutocompleteOption>();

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
	public AutocompleteOption SelectedItem
	{
		get => _selectedItems.FirstOrDefault();
		set
		{
			if (_selectedItems.FirstOrDefault() != value)
			{
				if (value != null)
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
				}
				else
				{
					_selectedItems.Clear(); // Handle clear case
					SelectedItemChanged.InvokeAsync(null);
				}

				// Always update the SelectedItems after modifying the list
				SelectedItemsChanged.InvokeAsync(_selectedItems);
			}
			//		if (_selectedItems.FirstOrDefault() != value && value != null)
			//		{
			//				if (_selectedItems.Count == 0)
			//				{
			//					_selectedItems.Add(value);
			//				}
			//				else
			//				{
			//					_selectedItems[0] = value;
			//				}

			//				SelectedItemChanged.InvokeAsync(value);
			//				SelectedItemsChanged.InvokeAsync(_selectedItems);
			//			}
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

	private void OnValueChanged(ChangeEventArgs e)
	{
		var args = (Item, e.Value?.ToString() ?? "");
		OnSelectItem.InvokeAsync(args);
	}

	//protected override void OnInitialized()
	//{
	//	if (!string.IsNullOrEmpty(InitialSelectedLabel) && InitialSelectedId != null /*&& InitialSelectedId > 0 funkar inte med negativ testdata*/)
	//	{
	//		SelectedItems = new List<AutocompleteOption>
	//		{
	//			new AutocompleteOption(InitialSelectedId.ToString()!, InitialSelectedLabel)
	//		};
	//	}
	//}
}
