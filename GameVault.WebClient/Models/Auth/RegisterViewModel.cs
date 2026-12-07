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

    [Required]
    public string Password { get; set; }

    [Required]
    public string Role { get; set; }
}
