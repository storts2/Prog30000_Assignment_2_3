using GameVault.WebClient.Models.Games;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

public class GamesController : Controller
{
    private readonly GameVaultApiService _apiService;

    public GamesController(GameVaultApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        var (isUnauthorized, games) = await _apiService.GetAllGames();

        if (isUnauthorized)
        {
            TempData["Error"] = "Please log in before navigating to the Video Games Page";
            return RedirectToAction("Login", "Auth");
        }

        return View(games);
    }

    public async Task<IActionResult> Details(int id)
    {
        VideoGameDetailsViewModel videoGame = await _apiService.GetVideoGameDetails(id);

        return View(videoGame);
    }

    public async Task<IActionResult> Delete(int id)
    {
        bool goodStatus = await _apiService.DeleteGameById(id);

        if (goodStatus)
        {
            TempData["Success"] = "Successfully deleted video game";
            return RedirectToAction("Index");
        }

        TempData["Error"] = "Could not delete video game, please make sure you are signed in as an Admin";
        return RedirectToAction("Index");
    }
}
