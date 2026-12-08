using GameVault.Api.DTOs;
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
    private readonly IStudioRepository _studioRepo;

    public GamesController(IGameRepository gameRepo,
        IStudioRepository studioRepo)
    {
        _gameRepo = gameRepo;
        _studioRepo = studioRepo;
    }

    [Authorize]
    [HttpGet]
    public IEnumerable<VideoGameDto> GetAllVideoGames()
    {
        IEnumerable<VideoGame> allGames = _gameRepo.GetAllVideoGames();

        IEnumerable<VideoGameDto> gameDtos = allGames.Select(game => new VideoGameDto
        {
            Id = game.Id,
            Title = game.Title,
            Genre = game.Genre,
            ReleaseYear = game.ReleaseYear,
            Price = game.Price,
            GameStudio = new GameStudioDto
            {
                Id = game.GameStudio.Id,
                Name = game.GameStudio.Name,
                Country = game.GameStudio.Country,
                FoundedYear = game.GameStudio.FoundedYear
            }
        });

        return gameDtos;
    }

    [Authorize]
    [HttpGet("genre/{genre}")]
    public IEnumerable<VideoGameDto> GetVideoGamesByGenre(string genre)
    {
        IEnumerable<VideoGame> games = _gameRepo.GetVideoGamesByGenre(genre);

        IEnumerable<VideoGameDto> gameDtos = games.Select(game => new VideoGameDto
        {
            Id = game.Id,
            Title = game.Title,
            Genre = game.Genre,
            ReleaseYear = game.ReleaseYear,
            Price = game.Price,
            GameStudio = new GameStudioDto
            {
                Id = game.GameStudio.Id,
                Name = game.GameStudio.Name,
                Country = game.GameStudio.Country,
                FoundedYear = game.GameStudio.FoundedYear
            }
        });

        return gameDtos;
    }

    [Authorize]
    [HttpGet("{id}")]
    public ActionResult<VideoGameDetailsDto> GetVideoGameById(int id)
    {
        VideoGame videoGame = _gameRepo.GetVideoGameById(id);

        if (videoGame == null)
        {
            return NotFound();
        }

        VideoGameDetailsDto gameDto = new VideoGameDetailsDto
        {
            Id = videoGame.Id,
            Title = videoGame.Title,
            Genre = videoGame.Genre,
            ReleaseYear = videoGame.ReleaseYear,
            Price = videoGame.Price,
            GameStudio = new GameStudioDto
            {
                Id = videoGame.GameStudio.Id,
                Name = videoGame.GameStudio.Name,
                Country = videoGame.GameStudio.Country,
                FoundedYear = videoGame.GameStudio.FoundedYear
            },
            Reviews = videoGame.Reviews.Select(review => new GameReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            }).ToList()
        };

        return Ok(gameDto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<VideoGame> CreateVideoGame(VideoGame videoGame)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (_studioRepo.GetStudioById(videoGame.GameStudioId) == null)
        {
            return BadRequest(
                "The selected game studio does not exist.");
        }

        VideoGame createdGame =
            _gameRepo.CreateVideoGame(videoGame);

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
