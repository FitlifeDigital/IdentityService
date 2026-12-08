namespace IdentityAPI.Models;

public record LoginResponse(string Token, string Role, DateTime ExpiresAtUtc);