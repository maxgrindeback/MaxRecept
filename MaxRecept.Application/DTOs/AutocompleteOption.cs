namespace MaxRecept.Application.DTOs;
public class AutocompleteOption
{
	public string Id { get; set; }
	public string Label { get; set; }

	public AutocompleteOption(string id, string label)
	{
		Id = id;
		Label = label;
	}
}
