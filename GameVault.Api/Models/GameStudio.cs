using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameVault.Api.Models;

public class GameStudio
{
    // EF core auto recognized Id as a primary key
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [StringLength(60)]
    public string Country { get; set; }

    [Range(1950, 2026)]
    public int FoundedYear { get; set; }

    [JsonIgnore]
    public ICollection<VideoGame> Games { get; set; } = new List<VideoGame>();
}
