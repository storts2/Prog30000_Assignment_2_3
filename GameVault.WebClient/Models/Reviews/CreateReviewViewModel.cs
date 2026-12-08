using System.ComponentModel.DataAnnotations;

namespace GameVault.WebClient.Models.Reviews;

public class CreateReviewViewModel
{
    [Required]
    [StringLength(80)]
    public string ReviewerName { get; set; }

    [Required]
    [Range(1, 10)]
    public int? Rating { get; set; }

    [Required]
    [StringLength(500)]
    public string Comment { get; set; }

    [Required]
    public int VideoGameId { get; set; }
}
