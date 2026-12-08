using GameVault.WebClient.Models.Auth;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

public class AuthController : Controller
{
    private readonly GameVaultApiService _apiService;

    public AuthController(GameVaultApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var tokenResponse = await _apiService.LoginAsync(model);
        if (tokenResponse == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        HttpContext.Session.SetString("JWToken", tokenResponse.Token);
        HttpContext.Session.SetString("UserEmail", tokenResponse.Email);
        HttpContext.Session.SetString("UserRole", tokenResponse.Roles[0]);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) 
        {
            TempData["Error"] = "Register failed, Please try again.";
            return View(model);
        } 

        bool response = await _apiService.RegisterAsync(model);

        if (!response)
        {
            TempData["Error"] = "Register failed, Please try again.";
            return View(model);
        }

        TempData["Success"] = "Registered successfully, Please sign in.";
        return RedirectToAction("Login", "Auth");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
