using GameVault.Api.Models;

namespace GameVault.Api.Repos;

public interface IGameRepository
{
    IEnumerable<VideoGame> GetAllVideoGames();
    IEnumerable<VideoGame> GetVideoGamesByGenre(string genre);
    VideoGame GetVideoGameById(int id);
    VideoGame CreateVideoGame(VideoGame videoGame);
    VideoGame UpdateVideoGame(int id, VideoGame videoGame);
    bool DeleteVideoGame(int id);
}
