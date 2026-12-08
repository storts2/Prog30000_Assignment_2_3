using GameVault.WebClient.Models.Games;

namespace GameVault.WebClient.Models.Studios;

public class StudioDetailsViewModel : StudioViewModel
{
    public ICollection<VideoGameViewModel> Games { get; set; }
}
