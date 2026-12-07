using GameVault.WebClient.Models.Reviews;

namespace GameVault.WebClient.Models.Games;

public class VideoGameDetailsViewModel : VideoGameViewModel
{
    public ICollection<GameReviewViewModel> Reviews { get; set; }
}
