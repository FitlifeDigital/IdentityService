namespace IdentityAPI.Models;

/// <summary>
/// DTO der returneres ved gyldigt login med det udstedte JWT-token, brugerens rolle og udløbstidspunkt.
/// </summary>
public record LoginResponse(string Token, string Role, DateTime ExpiresAtUtc);