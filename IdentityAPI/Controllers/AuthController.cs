using IdentityAPI.Models;
using IdentityAPI.Repositories;
using IdentityAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAPI.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepo userRepo;
    private readonly TokenService tokenService;

    public AuthController(IUserRepo userRepo, TokenService tokenService)
    {
        this.userRepo = userRepo;
        this.tokenService = tokenService;
    }

    [HttpPost("login")]
public ActionResult<LoginResponse> Login([FromBody] LoginRequest? dto)
{
    if (dto is null
        || string.IsNullOrWhiteSpace(dto.Username)
        || string.IsNullOrWhiteSpace(dto.Password)
        || !ModelState.IsValid)
        return BadRequest(new { message = "Brugernavn og kodeord er påkrævet" });

    try
    {
        var user = userRepo.ValidateUser(dto.Username, dto.Password);
        if (user == null)
            return Unauthorized(new { message = "Forkert brugernavn eller kodeord" });

        var (token, expires) = tokenService.CreateToken(user);
        return Ok(new LoginResponse(token, user.Role, expires));
    }
    catch (Exception)
    {
        return StatusCode(500, new { message = "Der opstod en fejl" });
    }
}
    }