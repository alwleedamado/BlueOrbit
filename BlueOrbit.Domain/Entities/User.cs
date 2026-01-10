using Microsoft.AspNetCore.Identity;

namespace BlueOrbit.Domain.Entities;

public class User : IdentityUser
{
    public string? Image { get; set; }
}
