using GameVault.Api.Models;
using GameVault.Api.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudiosController : Controller
{
    private readonly IStudioRepository _studioRepo;

    public StudiosController (IStudioRepository studioRepo)
    {
        _studioRepo = studioRepo;
    }

    [Authorize]
    [HttpGet("studios")]
    public IEnumerable<GameStudio> GetAllStudios()
    {
        return _studioRepo.GetAllStudios();
    }

    [Authorize]
    [HttpGet("studios/{id}")]
    public GameStudio GetStudioById(int id)
    {
        return _studioRepo.GetStudioById(id);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("studios")]
    public GameStudio CreateGameStudio(GameStudio gameStudio)
    {
        return _studioRepo.CreateGameStudio(gameStudio);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("studios/{id}")]
    public GameStudio UpdateGameStudio(int id, GameStudio gameStudio) 
    { 
        return _studioRepo.UpdateGameStudio(id, gameStudio);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("studios/{id}")]
    public bool DeleteGameStudio(int id)
    {
        return _studioRepo.DeleteGameStudio(id);
    }
}
