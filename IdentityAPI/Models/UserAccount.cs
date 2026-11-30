namespace IdentityAPI.Models;
public record UserAccount(string UserId, string UserName, string PasswordHash, string Role);