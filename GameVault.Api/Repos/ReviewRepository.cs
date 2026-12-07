using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repos;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<GameReview> GetGameReviewsByVideoGameId(int id)
    {
        return _context.GameReviews
            .Include(x => x.VideoGame)
            .Where(r => r.VideoGameId == id)
            .ToList();
    }

    public GameReview GetGameReviewById(int id)
    {
        return _context.GameReviews
            .Include(x => x.VideoGame)
            .FirstOrDefault(r => r.Id == id);
    }

    public GameReview CreateGameReview(GameReview gameReview)
    {
        _context.GameReviews.Add(gameReview);
        _context.SaveChanges();

        return gameReview;

    }

    public bool DeleteGameReviewById(int id)
    {
        GameReview gameReview = _context.GameReviews.FirstOrDefault(r => r.Id == id);

        if (gameReview == null)
        {
            return false;
        }

        _context.GameReviews.Remove(gameReview);
        _context.SaveChanges();

        return true;
    }
}
