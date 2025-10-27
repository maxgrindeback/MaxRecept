namespace MaxRecept.Domain.DTOs;
public class AutocompleteOptionDto
{
	public string Id { get; set; }
	public string Label { get; set; }
    public string? Category { get; set; }
    public bool IsGroupHeader { get; set; }

    public AutocompleteOptionDto(string id, string label, string? category)
    {
        Id = id;
		Label = label;
        Category = category;
    }

    public override string ToString() => Label ?? string.Empty; 
}