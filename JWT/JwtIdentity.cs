using Microsoft.AspNetCore.Identity;

namespace AssignmentOne.JWT;

public class JwtIdentity : IdentityUser
{
    public string RefreshToken { get; set; }
    public DateTime RefreshTokenExpires { get; set; }
}