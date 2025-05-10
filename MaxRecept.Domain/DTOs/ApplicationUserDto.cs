namespace MaxRecept.Domain.DTOs;

public class ApplicationUserDto
{
	public string Id { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
	public string Email { get; set; } = string.Empty;
	public int NumberOfRecipes { get; set; }
	public int NumberOfRatings { get; set; }
	public decimal AverageRating { get; set; }
    public string? ProfilePictureUrl { get; set; }
}
