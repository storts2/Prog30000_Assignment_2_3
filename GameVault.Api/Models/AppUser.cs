using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Models;

public class AppUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; }
}
