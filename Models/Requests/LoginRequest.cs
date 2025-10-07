namespace Bachend.Models.Requests;

public class LoginRequest
{
    public string Identifier { get; set; } = string.Empty; // email or Guid id
    public string Password { get; set; } = string.Empty;
    public string? Role { get; set; } // optional: "Admin" or "User"
}


