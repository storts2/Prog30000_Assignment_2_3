using GameVault.WebClient.Models.Reviews;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

public class ReviewsController : Controller
{
    private readonly GameVaultApiService _apiService;

    public ReviewsController(GameVaultApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var (isUnauthorized, games) = await _apiService.GetAllGames();

        if (isUnauthorized)
        {
            TempData["Error"] = "Please log in before navigating to the Games Review page";
            return RedirectToAction("Login", "Auth");
        }

        return View(games);
    }

    public async Task<IActionResult> Details(int id)
    {
        List<GameReviewViewModel> reviews = await _apiService.GetGameReviewsById(id);

        ViewBag.VideoGameId = id;

        return View(reviews);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateReviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Did not create the game review.";
            List<GameReviewViewModel> r = await _apiService.GetGameReviewsById(model.VideoGameId);
            ViewBag.VideoGameId = model.VideoGameId;
            return View("Details", r);
        }

        bool success = await _apiService.CreateGameReview(model);

        if (!success)
        {
            TempData["Error"] = "Could not create game review.";
            List<GameReviewViewModel> r = await _apiService.GetGameReviewsById(model.VideoGameId);
            ViewBag.VideoGameId = model.VideoGameId;
            return View("Details", r);
        }

        TempData["Success"] = "Successfully created game review!";
        return RedirectToAction("Details", new { id = model.VideoGameId });
    }

    public async Task<IActionResult> Delete(int id, int videoGameId)
    {
        bool goodStatus = await _apiService.DeleteReviewById(id);

        if (goodStatus)
        {
            TempData["Success"] = "Successfully deleted game review";
        }
        else
        {
            TempData["Error"] = "Could not delete game review, sign in as an admin";
        }

        return RedirectToAction("Details", new { id = videoGameId });
    }
}
