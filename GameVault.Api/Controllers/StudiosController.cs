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

    /// <summary>Get all studios.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    public IEnumerable<GameStudio> GetAllStudios()
    {
        return _studioRepo.GetAllStudios();
    }

    /// <summary>Get studio by id.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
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

    /// <summary>Create game studio.</summary>
    /// <response code="201">Resource created.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public ActionResult<GameStudio> CreateGameStudio(GameStudio gameStudio)
    {
        GameStudio createdStudio = _studioRepo.CreateGameStudio(gameStudio);

        return CreatedAtAction(
            nameof(GetStudioById),
            new { id = createdStudio.Id },
            createdStudio
        );
    }

    /// <summary>Update game studio.</summary>
    /// <response code="204">Operation completed.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    /// <response code="404">Resource not found.</response>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public ActionResult<GameStudio> UpdateGameStudio(int id, GameStudio gameStudio) 
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (id <= 0 || (gameStudio.Id != 0 && gameStudio.Id != id)) return BadRequest("Invalid or mismatched ID.");
        if (_studioRepo.GetStudioById(id) == null) return NotFound();
        return _studioRepo.UpdateGameStudio(id, gameStudio) == null ? NotFound() : NoContent();
    }

    /// <summary>Delete game studio.</summary>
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
