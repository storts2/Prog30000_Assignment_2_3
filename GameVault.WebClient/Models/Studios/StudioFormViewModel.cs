using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models.Studios;

public class StudioFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(60)]
    public string Country { get; set; }

    [Required]
    [Range(1950, 2026)]
    public int? FoundedYear { get; set; }
}
