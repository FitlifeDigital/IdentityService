namespace IdentityAPI.Models;

/// <summary>
/// Intern domænemodel for en brugerkonto med BCrypt-hashet adgangskode og tildelt rolle.
/// </summary>
public record UserAccount(Guid UserId, string UserName, string PasswordHash, string Role);