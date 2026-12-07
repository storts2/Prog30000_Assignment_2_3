using GameVault.Api.Models;

namespace GameVault.Api.Repos;

public interface IReviewRepository
{
    IEnumerable<GameReview> GetGameReviewsByVideoGameId(int id);
    GameReview GetGameReviewById(int id);
    GameReview CreateGameReview(GameReview gameReview);
    bool DeleteGameReviewById(int id);
}
