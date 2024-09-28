using MaxRecept.Domain.DTOs;
using Microsoft.AspNetCore.Components;

namespace MaxRecept.WebUI.Components.Pages;

public partial class CustomAutocomplete : ComponentBase
{
	IEnumerable<AutocompleteOption> SelectedItems = Array.Empty<AutocompleteOption>();

	[Parameter]
	public IEnumerable<AutocompleteOption> OnOptionsSearch { get; set; }

	[Parameter]
	public Func<AutocompleteOption, string> OptionText { get; set; }
}
