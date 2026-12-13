using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IdentityAPI.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IdentityAPI.Services;

/// <summary>
/// Opretter og signerer JWT-tokens (HMAC-SHA256) til autentificerede brugere.
/// </summary>
public class TokenService
{
    private readonly JwtSettings _settings;

    public TokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    /// <summary>
    /// Bygger et JWT-token med brugerens ID, brugernavn og rolle samt udløbstid i UTC.
    /// </summary>
    public (string Token, DateTime ExpiresAtUtc) CreateToken(UserAccount user)
    {
        // Claims indlejres i tokenet, så API-gatewayen og downstream microservices (Member-, Activity-
        // og TrainingPlanService) kan håndhæve rollebaseret adgang (RBAC) og ejerskab uden ekstra databaseopslag:
        // - sub: Brugerens faste GUID (bruges til at tjekke om et medlem/træner må se en given ressource)
        // - unique_name: Brugernavn til visning
        // - Role: "trainer" eller "member"
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        // Signerer tokenet symmetrisk med HMAC-SHA256, så enhver manipulation af claims afvises ved validering.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_settings.ExpiresMinutes);

        var jwt = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}