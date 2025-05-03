namespace MaxRecept.Domain.DTOs;

public class ImageDto
{
	public int Id { get; set; }
	public string Url { get; set; } = string.Empty;
	public string FileName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}