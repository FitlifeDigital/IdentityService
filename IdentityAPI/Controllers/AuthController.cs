using IdentityAPI.Models;
using IdentityAPI.Repositories;
using IdentityAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdentityAPI.Controllers;

/// <summary>
/// Håndterer autentificering af medlemmer og trænere og udsteder JWT-tokens,
/// som valideres af API-gatewayen og de øvrige microservices (Princip 3: Sikkerhed og samtykke først).
/// </summary>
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

    /// <summary>
    /// Validerer loginoplysninger og returnerer et signeret JWT-token samt brugerens rolle.
    /// </summary>
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest? dto)
    {
        // Afvis tomme eller ufuldstændige kald tidligt med 400 Bad Request.
        if (dto is null
            || string.IsNullOrWhiteSpace(dto.Username)
            || string.IsNullOrWhiteSpace(dto.Password)
            || !ModelState.IsValid)
            return BadRequest(new { message = "Brugernavn og kodeord er påkrævet" });

        try
        {
            // Returnerer samme generiske 401-fejl uanset om brugernavnet eller kodeordet er forkert,
            // så en angriber ikke kan gætte, hvilke brugernavne der eksisterer (user enumeration).
            var user = userRepo.ValidateUser(dto.Username, dto.Password);
            if (user == null)
                return Unauthorized(new { message = "Forkert brugernavn eller kodeord" });

            var (token, expires) = tokenService.CreateToken(user);
            return Ok(new LoginResponse(token, user.Role, expires));
        }
        catch (Exception)
        {
            // Skjuler interne exceptions/stacktraces for klienten og returnerer en kontrolleret 500-fejl.
            return StatusCode(500, new { message = "Der opstod en fejl" });
        }
    }
}