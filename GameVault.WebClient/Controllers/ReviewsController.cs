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
            TempData["Error"] = "Please log in before navigating to the games review page";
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
            TempData["Error"] = "Please enter valid review information.";

            var game = await _apiService
                .GetVideoGameDetails(model.VideoGameId);

            ViewData["ReviewForm"] = model;

            return View("~/Views/Games/Details.cshtml", game);
        }

        bool success = await _apiService.CreateGameReview(model);

        if (!success)
        {
            TempData["Error"] = "Could not create game review.";

            var game = await _apiService
                .GetVideoGameDetails(model.VideoGameId);

            ViewData["ReviewForm"] = model;

            return View("~/Views/Games/Details.cshtml", game);
        }

        TempData["Success"] = "Successfully created game review!";

        return RedirectToAction(
            "Details",
            "Games",
            new { id = model.VideoGameId });
    }



    [HttpPost]
    public async Task<IActionResult> Delete(int id, int videoGameId)
    {
        bool goodStatus = await _apiService.DeleteReviewById(id);

        if (goodStatus)
        {
            TempData["Success"] = "Successfully deleted game review.";
        }
        else
        {
            TempData["Error"] = "Could not delete game review.";
        }

        return RedirectToAction(
            "Details",
            "Games",
            new { id = videoGameId });
    }

}
