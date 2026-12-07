using GameVault.WebClient.Models.Studios;

namespace GameVault.WebClient.Models.Games;

public class VideoGameViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public decimal Price { get; set; }

    public StudioViewModel GameStudio { get; set; }
}
