namespace IdentityAPI.Services;

/// <summary>
/// Konfigurationsmodel for udstedelse og signering af JWT-tokens (bindes fra sektionen "Jwt").
/// </summary>
public class JwtSettings
{
    // Hemmelig signeringsnøgle (skal være mindst 32 tegn til HMAC-SHA256).
    public string Key { get; set; } = "";

    // Udsteder (iss) og målgruppe (aud), som API-gatewayen og microservices validerer imod.
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";

    // Tokenets levetid i minutter (standard: 60 minutter for at begrænse risikoen ved stjålne tokens).
    public int ExpiresMinutes { get; set; } = 60;
}