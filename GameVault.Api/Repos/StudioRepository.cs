using GameVault.Api.Data;
using GameVault.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Repos;

public class StudioRepository : IStudioRepository
{
    private readonly AppDbContext _context;
    public StudioRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<GameStudio> GetAllStudios()
    {
        return _context.GameStudios
            .Include(s => s.Games)
            .ToList();
    }

    public GameStudio GetStudioById(int id)
    {
        return _context.GameStudios
            .Include(s => s.Games)
            .FirstOrDefault(s => s.Id == id);
    }

    public GameStudio CreateGameStudio(GameStudio gameStudio)
    {
        _context.GameStudios.Add(gameStudio);
        _context.SaveChanges();

        return gameStudio;
    }

    public GameStudio UpdateGameStudio(int id, GameStudio gameStudio)
    {
        var existingStudio = _context.GameStudios.FirstOrDefault(s => s.Id == id);

        if (existingStudio == null)
        {
            return null;
        }

        existingStudio.Name = gameStudio.Name;
        existingStudio.Country = gameStudio.Country;
        existingStudio.FoundedYear = gameStudio.FoundedYear;

        _context.SaveChanges();

        return existingStudio;
    }

    public bool DeleteGameStudio(int id)
    {
        GameStudio gameStudio = _context.GameStudios.FirstOrDefault(s => s.Id == id);

        if (gameStudio == null) 
        {
            return false;
        }

        _context.GameStudios.Remove(gameStudio);
        _context.SaveChanges();

        return true;
    }
}
