using GameVault.Api.DTOs;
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
    [HttpGet]
    public IEnumerable<GameStudio> GetAllStudios()
    {
        return _studioRepo.GetAllStudios();
    }

    [Authorize]
    [HttpGet("{id}")]
    public ActionResult<StudioDto> GetStudioById(int id)
    {
        GameStudio gameStudio = _studioRepo.GetStudioById(id);

        if (gameStudio == null) 
        {
            return NotFound();
        }

        StudioDto studioDto = new StudioDto();

        studioDto.Id = gameStudio.Id;
        studioDto.Name = gameStudio.Name;
        studioDto.Country = gameStudio.Country;
        studioDto.FoundedYear = gameStudio.FoundedYear;
        studioDto.Games = gameStudio.Games.Select(game => new VideoGameDto
        {
            Id = game.Id,
            Title = game.Title,
            Genre = game.Genre,
            ReleaseYear = game.ReleaseYear,
            Price = game.Price
        }).ToList();

        return studioDto;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<GameStudio> CreateGameStudio(GameStudio gameStudio)
    {
        GameStudio createdStudio = _studioRepo.CreateGameStudio(gameStudio);

        return CreatedAtAction(
            nameof(GetStudioById),
            new { id = createdStudio.Id },
            createdStudio
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public ActionResult<GameStudio> UpdateGameStudio(int id, GameStudio gameStudio) 
    {
        return Ok(_studioRepo.UpdateGameStudio(id, gameStudio));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public ActionResult DeleteGameStudio(int id)
    {
        bool status = _studioRepo.DeleteGameStudio(id);

        if (status)
        {
            return NoContent();
        }

        return NotFound();
    }
}
