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

    public ReviewsController(IReviewRepository reviewRepo)
    {
        _reviewRepo = reviewRepo;
    }

    [Authorize]
    [HttpGet("game/{id}")]
    public IEnumerable<GameReview> GetGameReviewsByVideoGameId(int id)
    {
        return _reviewRepo.GetGameReviewsByVideoGameId(id);
    }

    [Authorize]
    [HttpGet]
    public ActionResult<GameReview> GetGameReviewById(int id)
    {
        GameReview gameReview = _reviewRepo.GetGameReviewById(id);

        if (gameReview == null)
        {
            return NotFound();
        }

        return gameReview;
    }

    [Authorize]
    [HttpPost]
    public ActionResult<GameReview> CreateGameReview(GameReview gameReview)
    {
        GameReview createdReview = _reviewRepo.CreateGameReview(gameReview);

        return CreatedAtAction(
            nameof(GetGameReviewById),
            new { id = createdReview.Id },
            createdReview
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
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
