using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repos;

public class GameRepository : IGameRepository
{
    private readonly AppDbContext _context;

    public GameRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<VideoGame> GetAllVideoGames()
    {
        return _context.VideoGames
            .Include(g => g.GameStudio)
            .ToList();
    }

    public IEnumerable<VideoGame> GetVideoGamesByGenre(string genre)
    {
        return _context.VideoGames
            .Include(g => g.GameStudio)
            .Where(g => g.Genre == genre)
            .ToList();
    }

    public VideoGame GetVideoGameById(int id)
    {
        return _context.VideoGames
            .Include(g => g.GameStudio)
            .Include(g => g.Reviews)
            .FirstOrDefault(g => g.Id == id);
    }

    public VideoGame CreateVideoGame(VideoGame videoGame)
    {
        _context.VideoGames.Add(videoGame);
        _context.SaveChanges();

        return videoGame;
    }

    public VideoGame UpdateVideoGame(int id, VideoGame videoGame)
    {
        var existingGame = _context.VideoGames.FirstOrDefault(g => g.Id == id);

        if (existingGame == null)
        {
            return null;
        }

        existingGame.Title = videoGame.Title;
        existingGame.Genre = videoGame.Genre;
        existingGame.ReleaseYear = videoGame.ReleaseYear;
        existingGame.Price = videoGame.Price;
        existingGame.GameStudioId = videoGame.GameStudioId;

        _context.SaveChanges();

        return existingGame;
    }

    public bool DeleteVideoGame(int id)
    {
        VideoGame videoGame = _context.VideoGames.FirstOrDefault(g => g.Id == id);

        if (videoGame == null) 
        {
            return false;
        }

        _context.VideoGames.Remove(videoGame);
        _context.SaveChanges();

        return true;
    }
}
