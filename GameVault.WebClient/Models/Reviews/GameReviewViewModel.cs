namespace GameVault.WebClient.Models.Reviews;

public class GameReviewViewModel
{
    public int Id { get; set; }
    public string ReviewerName { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}
