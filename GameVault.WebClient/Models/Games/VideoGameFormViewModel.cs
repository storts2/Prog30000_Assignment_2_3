using GameVault.WebClient.Models.Studios;
using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models.Games;

public class VideoGameFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; }

    [Required]
    [StringLength(50)]
    public string Genre { get; set; }

    [Required]
    [Range(1970, 2026)]
    public int? ReleaseYear { get; set; }

    [Required]
    [Range(0, 500)]
    public decimal? Price { get; set; }

    [Required]
    public int GameStudioId { get; set; }

    public List<StudioViewModel>? Studios { get; set; }
}
