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

    /// <summary>Get all video games.</summary>
    /// <response code="200">Successful request</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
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

    /// <summary>Get all video games.</summary>
    /// <response code="200">Successful request</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [Authorize]
    [HttpGet("genre/{genre}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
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

    /// <summary>Get video game by id.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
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

    /// <summary>Create video game.</summary>
    /// <response code="201">Resource created.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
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

    /// <summary>Update video game.</summary>
    /// <response code="204">Operation completed.</response>
    /// <response code="400">Invalid Request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public ActionResult<VideoGame> UpdateVideoGame(int id, VideoGame videoGame)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        if (id <= 0 || (videoGame.Id != 0 && videoGame.Id != id))
        {
            return BadRequest("Invalid or mismatched ID.");
        }
        if (_gameRepo.GetVideoGameById(id) == null)
        {
            return NotFound();
        }
        if (_studioRepo.GetStudioById(videoGame.GameStudioId) == null)
        {
            return BadRequest("The selected game studio does not exist.");
        }
        return _gameRepo.UpdateVideoGame(id, videoGame) == null ? NotFound() : NoContent();
    }

    /// <summary>Delete video game.</summary>
    /// <response code="204">Operation completed.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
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
