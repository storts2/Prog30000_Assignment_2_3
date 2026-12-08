using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GameVault.Api.Models;

public class VideoGame
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; }

    [Required]
    [StringLength(50)]
    public string Genre { get; set; }

    [Range(1970, 2026)]
    public int ReleaseYear { get; set; }

    [Range(0, 500)]
    public decimal Price { get; set; }

    // EF Core auto picks this up as a foreign key
    public int GameStudioId { get; set; }

    public GameStudio? GameStudio { get; set; }

    [JsonIgnore]
    public ICollection<GameReview> Reviews { get; set; } = new List<GameReview>();
}
