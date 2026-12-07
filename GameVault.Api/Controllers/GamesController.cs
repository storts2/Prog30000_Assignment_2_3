using GameVault.Api.Models;
using GameVault.Api.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GamesController : Controller
{
    private readonly IGameRepository _gameRepo;

    public GamesController(IGameRepository gameRepo)
    {
        _gameRepo = gameRepo;
    }

    [Authorize]
    [HttpGet]
    public IEnumerable<VideoGame> GetAllVideoGames()
    {
        return _gameRepo.GetAllVideoGames();
    }

    [Authorize]
    [HttpGet("genre/{genre}")]
    public IEnumerable<VideoGame> GetVideoGamesByGenre(string genre)
    {
        return _gameRepo.GetVideoGamesByGenre(genre);
    }

    [Authorize]
    [HttpGet("{id}")]
    public VideoGame GetVideoGameById(int id)
    {
        return _gameRepo.GetVideoGameById(id);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public VideoGame CreateVideoGame(VideoGame videoGame)
    {
        return _gameRepo.CreateVideoGame(videoGame);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public VideoGame UpdateVideoGame(int id, VideoGame videoGame)
    {
        return _gameRepo.UpdateVideoGame(id, videoGame);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public bool DeleteVideoGame(int id)
    {
        return _gameRepo.DeleteVideoGame(id);
    }
}
