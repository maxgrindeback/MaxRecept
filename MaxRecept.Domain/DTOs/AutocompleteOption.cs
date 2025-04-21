namespace MaxRecept.Domain.DTOs;
public class AutocompleteOption
{
	public string Id { get; set; }
	public string Label { get; set; }
    public string? Category { get; set; }
    public bool IsGroupHeader { get; set; }

    public AutocompleteOption(string id, string label, string? category)
    {
        Id = id;
		Label = label;
        Category = category;
    }
}
