using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models.Auth;

public class RegisterViewModel
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password needs, Min 6 characters, A-Z, 0-9, Special Character")]
    [MinLength(6)]
    public string Password { get; set; }

    [Required]
    public string Role { get; set; }
}
