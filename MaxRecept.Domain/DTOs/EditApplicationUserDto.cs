using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Domain.DTOs;

public class EditApplicationUserDto
{
	public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Användarnamn krävs")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Användarnamn får vara mellan 3 och 30 tecken")]
    public string UserName { get; set; } = string.Empty;

    public string? ProfilePictureUrl { get; set; }
}
