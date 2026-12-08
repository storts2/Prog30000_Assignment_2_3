using GameVault.WebClient.Models.Studios;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

public class StudiosController : Controller
{
    private readonly GameVaultApiService _apiService;

    public StudiosController(GameVaultApiService gameVaultApiService)
    {
        _apiService = gameVaultApiService;
    }

    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin" && HttpContext.Session.GetString("UserRole") != "Gamer")
        {
            TempData["Error"] = "Please log in before navigating to the Game Studios Page";
            return RedirectToAction("Login", "Auth");
        }

        List<StudioViewModel> studios = await _apiService.GetAllStudios();

        return View(studios);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin" && HttpContext.Session.GetString("UserRole") != "Gamer")
        {
            TempData["Error"] = "Please log in before navigating to the Game Studios Details page";
            return RedirectToAction("Login", "Auth");
        }

        StudioDetailsViewModel studio = await _apiService.GetStudioById(id);

        return View(studio);
    }

    public async Task<IActionResult> Update(int id)
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin")
        {
            TempData["Error"] = "Cannot update studios. Please make sure you are signed in as an Admin.";
            return RedirectToAction("Index");
        }

        StudioDetailsViewModel studio = await _apiService.GetStudioById(id);

        StudioFormViewModel studioFormModel = new StudioFormViewModel();

        studioFormModel.Id = studio.Id;
        studioFormModel.Name = studio.Name;
        studioFormModel.Country = studio.Country;
        studioFormModel.FoundedYear = studio.FoundedYear;

        return View(studioFormModel);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(StudioFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Update", model);
        }

        bool success = await _apiService.UpdateStudio(model.Id, model);

        if (!success)
        {
            TempData["Error"] = "Could not update Game Studio.";
            return View("Update", model);
        }

        TempData["Success"] = "Successfully updated Game Studio!";
        return RedirectToAction("Index");
    }
}
