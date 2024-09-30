using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Shared;

public partial class CustomAutocomplete : ComponentBase
{
	public IEnumerable<AutocompleteOption> SelectedItems { get; private set; } = Array.Empty<AutocompleteOption>();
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
