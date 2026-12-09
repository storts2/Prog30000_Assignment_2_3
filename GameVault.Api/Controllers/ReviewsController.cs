using GameVault.Api.DTOs;
using GameVault.Api.Models;
using GameVault.Api.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[Route("api/[Controller]")]
[ApiController]
public class ReviewsController : Controller
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IGameRepository _gameRepo;

    public ReviewsController(IReviewRepository reviewRepo, IGameRepository gameRepo)
    {
        _reviewRepo = reviewRepo;
        _gameRepo = gameRepo;
    }

    /// <summary>Get game reviews by video game id.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [Authorize]
    [HttpGet("game/{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IEnumerable<GameReviewDto> GetGameReviewsByVideoGameId(int id)
    {
        IEnumerable<GameReview> reviews = _reviewRepo.GetGameReviewsByVideoGameId(id);

        IEnumerable<GameReviewDto> reviewDtos = reviews.Select(review => new GameReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        });

        return reviewDtos;
    }

    /// <summary>Get game review by id.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize]
    [HttpGet("{id:int}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    public ActionResult<GameReview> GetGameReviewById(int id)
    {
        GameReview gameReview = _reviewRepo.GetGameReviewById(id);

        if (gameReview == null)
        {
            return NotFound();
        }

        return gameReview;
    }

    /// <summary>Create game review.</summary>
    /// <response code="201">Resource created.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public ActionResult<GameReview> CreateGameReview(GameReview gameReview)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (_gameRepo.GetVideoGameById(gameReview.VideoGameId) == null)
            return BadRequest("The selected video game does not exist.");

        GameReview createdReview =
            _reviewRepo.CreateGameReview(gameReview);

        return CreatedAtAction(
            nameof(GetGameReviewById),
            new { id = createdReview.Id },
            createdReview
        );
    }

    /// <summary>Delete game review by id.</summary>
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
    public ActionResult DeleteGameReviewById(int id)
    {
        bool status = _reviewRepo.DeleteGameReviewById(id);

        if (status)
        {
            return NoContent();
        }

        return NotFound();
    }
}
