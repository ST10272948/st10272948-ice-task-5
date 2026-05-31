using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Contracts.Auth;

public class RegisterRequest
{
    [Required]
    [MinLength(3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    // For demo purposes, allowing role selection at registration.
    [Required]
    [RegularExpression("^(Admin|User)$", ErrorMessage = "Role must be Admin or User.")]
    public string Role { get; set; } = "User";
}
