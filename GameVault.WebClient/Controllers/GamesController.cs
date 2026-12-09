using GameVault.WebClient.Models.Games;
using GameVault.WebClient.Models.Studios;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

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
            TempData["Error"] = "Please log in before navigating to the video games page";
            return RedirectToAction("Login", "Auth");
        }

        return View(games);
    }

    public async Task<IActionResult> Genre(string genre)
    {
        if (string.IsNullOrWhiteSpace(genre))
        {
            TempData["Error"] = "Please enter a genre to search.";
            return RedirectToAction("Index");
        }

        var (isUnauthorized, games) = await _apiService.GetAllGamesByGenre(genre);

        if (isUnauthorized)
        {
            TempData["Error"] = "Please log in before navigating to the video games page";
            return RedirectToAction("Login", "Auth");
        }

        if (games.Count == 0)
        {
            TempData["Error"] = "No games belong to that genre";
            return RedirectToAction("Index");
        }

        return View("Index", games);
    }

    public async Task<IActionResult> Details(int id)
    {
        VideoGameDetailsViewModel videoGame = await _apiService.GetVideoGameDetails(id);

        return View(videoGame);
    }

    public async Task<IActionResult> Update(int id)
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin")
        {
            TempData["Error"] = "Can not update video games, please make sure you are signed in as an admin";
            return RedirectToAction("Index");
        }

        VideoGameDetailsViewModel videoGame = await _apiService.GetVideoGameDetails(id);
        List<StudioViewModel> studios = await _apiService.GetAllStudios();

        VideoGameFormViewModel videoGameFormModel = new VideoGameFormViewModel();

        videoGameFormModel.Id = videoGame.Id;
        videoGameFormModel.Title = videoGame.Title;
        videoGameFormModel.Genre = videoGame.Genre;
        videoGameFormModel.ReleaseYear = videoGame.ReleaseYear;
        videoGameFormModel.Price = videoGame.Price;
        videoGameFormModel.GameStudioId = videoGame.GameStudio.Id;
        videoGameFormModel.Studios = studios;

        return View(videoGameFormModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit (VideoGameFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Studios = await _apiService.GetAllStudios();
            return View("Update", model);
        }

        bool success = await _apiService.UpdateGame(model.Id, model);

        if (!success)
        {
            TempData["Error"] = "Could not update video game.";
            model.Studios = await _apiService.GetAllStudios();
            return View("Update", model);
        }

        TempData["Success"] = "Successfully updated video game!";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Create()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin")
        {
            TempData["Error"] = "Can not create video games, please make sure you are signed in as an admin";
            return RedirectToAction("Index");
        }

        List<StudioViewModel> studios = await _apiService.GetAllStudios();

        VideoGameFormViewModel videoGameFormModel = new VideoGameFormViewModel();

        videoGameFormModel.Studios = studios;

        return View(videoGameFormModel);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGame(VideoGameFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Studios = await _apiService.GetAllStudios();
            return View("Create", model);
        }

        bool success = await _apiService.CreateVideoGame(model);

        if (!success)
        {
            TempData["Error"] = "Could not create video game.";
            model.Studios = await _apiService.GetAllStudios();
            return View("Create", model);
        }

        TempData["Success"] = "Successfully created video game!";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        bool goodStatus = await _apiService.DeleteGameById(id);

        if (goodStatus)
        {
            TempData["Success"] = "Successfully deleted video game";
            return RedirectToAction("Index");
        }

        TempData["Error"] = "Could not delete video game, please make sure you are signed in as an admin";
        return RedirectToAction("Index");
    }
}
