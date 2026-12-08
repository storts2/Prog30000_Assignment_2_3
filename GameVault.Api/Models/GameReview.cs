using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Models;

public class GameReview
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string ReviewerName { get; set; }

    [Range(1, 10)]
    public int Rating { get; set; }

    [Required]
    [StringLength(500)]
    public string Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // EF Core recognizes this as a foreign key automatically
    public int VideoGameId { get; set; }

    public VideoGame? VideoGame { get; set; }
}
