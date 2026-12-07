using GameVault.Api.Models;

namespace GameVault.Api.Repos;

public interface IStudioRepository
{
    IEnumerable<GameStudio> GetAllStudios();
    GameStudio GetStudioById(int id);
    GameStudio CreateGameStudio(GameStudio gameStudio);
    GameStudio UpdateGameStudio(int id, GameStudio gameStudio);
    bool DeleteGameStudio(int id);
}
