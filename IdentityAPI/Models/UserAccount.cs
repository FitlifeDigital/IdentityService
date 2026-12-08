namespace IdentityAPI.Models;

public record UserAccount(Guid UserId, string UserName, string PasswordHash, string Role);