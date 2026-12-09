using Castle.Core.Configuration;
using GameVault.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GameVault.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IWebHostEnvironment _environment;

    public AuthController(UserManager<AppUser> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager, IWebHostEnvironment environment)
    {
        _userManager = userManager;
        _configuration = configuration;
        _roleManager = roleManager;
        _environment = environment;
    }

    /// <summary>Register.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    /// <response code="403">Insufficient permissions.</response>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Register([FromBody] RegisterDto model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (model.Role is not ("Gamer" or "Admin"))
        {
            return BadRequest(new { Message = "Role must be Gamer or Admin" });
        }

        if(model.Role == "Admin" && !_environment.IsDevelopment() && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (!await _roleManager.RoleExistsAsync(model.Role))
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(model.Role));
            if (!roleResult.Succeeded && !await _roleManager.RoleExistsAsync(model.Role))
            {
                return BadRequest(roleResult.Errors);
            }
        }

        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
            return BadRequest(new { Message = "Email is already registered." });

        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        var assignment = await _userManager.AddToRoleAsync(user, model.Role);
        if (!assignment.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return BadRequest(assignment.Errors);
        }
        
        return Ok(new { Message = $"User registered successfully with '{model.Role}' role." });
    }

    /// <summary>Login.</summary>
    /// <response code="200">Successful request.</response>
    /// <response code="400">Invalid request.</response>
    /// <response code="401">Authentication required or invalid credentials.</response>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Login([FromBody] LoginDto model)d
    {
        AppUser? user = await _userManager.FindByEmailAsync(model.Email);

        if (user == null)
        {
            return Unauthorized();
        }

        bool verifyPassword = await _userManager.CheckPasswordAsync(user, model.Password);

        if (!verifyPassword)
        {
            return Unauthorized();
        }

        IList<string> userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Count == 0)
        {
            return Unauthorized();
        }

        List<Claim> authClaims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (string role in userRoles)
        {
            authClaims.Add(new Claim(ClaimTypes.Role, role));
        }

        SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt:Key.")));
        JwtSecurityToken token = new JwtSecurityToken(issuer: _configuration["Jwt:Issuer"], audience: _configuration["Jwt:Audience"], expires:
            DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:DurationInMinutes", 60)), claims: authClaims, signingCredentials: new SigningCredentials(signingKey,
            SecurityAlgorithms.HmacSha256));

        return Ok(new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = user.Email,
            FullName = user.FullName,
            Expiration = token.ValidTo,
            Roles = userRoles
        });
    }
}
