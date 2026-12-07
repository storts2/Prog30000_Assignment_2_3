using GameVault.Api.Models;
using GameVault.Api.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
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
    public ActionResult<VideoGame> GetVideoGameById(int id)
    {
        VideoGame videoGame = _gameRepo.GetVideoGameById(id);

        if (videoGame == null) 
        {
            return NotFound();
        }

        return videoGame;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<VideoGame> CreateVideoGame(VideoGame videoGame)
    {
        VideoGame createdGame = _gameRepo.CreateVideoGame(videoGame);

        return CreatedAtAction(
           nameof(GetVideoGameById),
           new { id = createdGame.Id },
           createdGame
       );
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public ActionResult<VideoGame> UpdateVideoGame(int id, VideoGame videoGame)
    {
        return Ok(_gameRepo.UpdateVideoGame(id, videoGame));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public ActionResult DeleteVideoGame(int id)
    {
        bool status = _gameRepo.DeleteVideoGame(id);

        if (status)
        {
            return NoContent();
        }

        return NotFound();
    }
}
