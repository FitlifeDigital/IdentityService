namespace IdentityAPI.Models;

/// <summary>
/// DTO for indgående login-forespørgsel til POST /auth/login.
/// </summary>
public record LoginRequest(string Username, string Password);