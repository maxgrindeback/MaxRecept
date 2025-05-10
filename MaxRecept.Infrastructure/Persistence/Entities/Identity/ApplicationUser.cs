using Microsoft.AspNetCore.Identity;

namespace MaxRecept.Infrastructure.Persistence.Entities.Identity;

public class ApplicationUser : IdentityUser
{
    public string? ProfilePictureUrl { get; set; }
}